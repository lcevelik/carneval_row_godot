#!/usr/bin/env python3
"""Generate Carnival Row game assets using Imagen 4.0."""

import os
import sys
import time
from pathlib import Path

from google import genai
from google.genai import types

API_KEY = os.environ.get("GOOGLE_API_KEY", "")
if not API_KEY:
    print("ERROR: GOOGLE_API_KEY not set")
    sys.exit(1)

client = genai.Client(api_key=API_KEY)
MODEL  = "imagen-4.0-generate-001"

OUT_ROOMS = Path(__file__).parent / "assets/images/rooms"
OUT_CHARS = Path(__file__).parent / "assets/images/characters"
OUT_ROOMS.mkdir(parents=True, exist_ok=True)
OUT_CHARS.mkdir(parents=True, exist_ok=True)

STYLE_SUFFIX = (
    "pixel art RPG game asset, top-down 2D view, dark atmospheric lighting, "
    "Victorian steampunk Edwardian fantasy aesthetic, no text, no UI elements, "
    "Carnival Row dark fantasy setting"
)

ROOMS = [
    ("apartment", "16:9",
     "Top-down 2D pixel art game background, interior of a Victorian cartographer's apartment at night, "
     "dark warm wooden plank floor, tall bookcase along one wall filled with charts and leather-bound books, "
     "cluttered writing desk with scattered maps and an ink quill, stone fireplace with glowing orange embers, "
     "worn rugs on floor, moonlit window with blue-gray light, warm amber candle glow, dusty and cozy, "
     + STYLE_SUFFIX),

    ("carnival_row", "16:9",
     "Top-down 2D pixel art game background, Carnival Row Victorian steampunk night market street, "
     "dark wet cobblestone pavement reflecting gas lamp amber light, "
     "two rows of market stalls with striped red-and-gold canvas awnings displaying wares, "
     "tall ornate black iron gas lamp posts with warm glowing lanterns, "
     "central decorative stone fountain with faint blue magical glow, "
     "coal smoke and low fog drifting between stalls, deep midnight blue sky above rooftops, "
     "warm amber gas pools contrasting with cool dark shadows, atmospheric noir, "
     + STYLE_SUFFIX),

    ("docklands", "16:9",
     "Top-down 2D pixel art game background, industrial Victorian waterfront docklands at night, "
     "dark planked dock platform, heavy wooden crates and iron-banded barrels stacked along edges, "
     "large iron anchors and coiled ropes, iron pipe railing at dock edge, "
     "dark murky water below reflecting cold blue-gray light, "
     "distant factory chimney stacks with ember sparks, "
     "dim lanterns casting small pools of cold light, industrial grime and sea salt atmosphere, "
     + STYLE_SUFFIX),

    ("black_row", "16:9",
     "Top-down 2D pixel art game background, Black Row rundown Victorian tenement back alley at night, "
     "dark crumbling cobblestone alley floor with cracks and moss, "
     "ancient crumbling stone pillars supporting decayed archways, "
     "scattered rubble and broken crates, iron brazier with small orange fire glow, "
     "oppressive narrow alley between tall dark tenement buildings, "
     "deep purple-black shadows, only the brazier provides warmth, poverty and despair atmosphere, "
     + STYLE_SUFFIX),

    ("underneath", "16:9",
     "Top-down 2D pixel art game background, ancient underground stone tunnel chamber, "
     "rough-hewn stone floor and walls, iron braziers on tripod stands casting warm amber orange fire glow, "
     "old stone chambers cut into rock walls, a large locked chest in one chamber, "
     "ancient carved runes on stone surfaces with faint green-blue magical bioluminescence, "
     "deep shadows, mysterious and ancient atmosphere, feel of hidden history, "
     + STYLE_SUFFIX),
]

CHARACTERS = [
    ("mira", "1:1",
     "Pixel art character sprite front view, female Human protagonist named Mira, "
     "Victorian steampunk Edwardian style, dark auburn hair pinned up, "
     "long dark coat with leather satchel and rolled map, knee-high boots, "
     "determined intelligent expression, warm olive complexion, "
     "full body standing pose facing viewer, white background, game sprite, "
     + STYLE_SUFFIX),

    ("krill", "1:1",
     "Pixel art character sprite front view, male Human constable named Krill, "
     "Victorian steampunk police uniform, dark navy coat with brass buttons, "
     "constable's cap, strong jaw, dark wavy hair, stern professional expression, "
     "full body standing pose facing viewer, white background, game sprite, "
     + STYLE_SUFFIX),

    ("torin", "1:1",
     "Pixel art character sprite front view, Trow (stone troll fae) named Torin, "
     "large muscular humanoid with grey-blue stone-like skin, heavy build, "
     "dark grey working clothes, merchant's apron, kind weathered face, large hands, "
     "full body standing pose facing viewer, white background, game sprite, "
     + STYLE_SUFFIX),

    ("verity", "1:1",
     "Pixel art character sprite front view, Pix (fairy fae) named Verity, "
     "tall slender humanoid with large iridescent gossamer dragonfly wings, "
     "lavender skin tone, violet hair, large purple eyes, "
     "elegant worn purple dress with patches, bare feet, graceful stance, "
     "wings catching light with cyan-magenta iridescence, "
     "full body standing pose facing viewer, white background, game sprite, "
     + STYLE_SUFFIX),

    ("crane", "1:1",
     "Pixel art character sprite front view, male Human villain named Crane, "
     "dark red worn coat, scarred face, intense burning eyes, "
     "black leather gloves, imposing tall figure, dangerous aura, "
     "full body standing pose facing viewer, white background, game sprite, "
     + STYLE_SUFFIX),

    ("pix_npc", "1:1",
     "Pixel art character sprite front view, Pix (fairy fae) merchant NPC, "
     "slender humanoid with translucent gossamer iridescent wings, "
     "olive-purple skin, dark hair, street merchant clothes with colorful sash, "
     "friendly expression, trinkets and goods on belt, "
     "full body standing pose facing viewer, white background, game sprite, "
     + STYLE_SUFFIX),

    ("trow_worker", "1:1",
     "Pixel art character sprite front view, Trow (stone troll fae) dock worker NPC, "
     "large muscular humanoid with grey stone-like skin, "
     "simple dark working clothes, rolled sleeves, strong and tired expression, "
     "full body standing pose facing viewer, white background, game sprite, "
     + STYLE_SUFFIX),
]

def generate_image(name: str, prompt: str, aspect: str, out_path: Path) -> bool:
    if out_path.exists():
        print(f"  SKIP (exists): {out_path.name}")
        return True
    print(f"  Generating: {out_path.name} ...")
    try:
        resp = client.models.generate_images(
            model=MODEL,
            prompt=prompt,
            config=types.GenerateImagesConfig(
                number_of_images=1,
                aspect_ratio=aspect,
                output_mime_type="image/png",
            ),
        )
        if not resp.generated_images:
            print(f"  ERROR: no images returned for {name}")
            return False
        img_bytes = resp.generated_images[0].image.image_bytes
        out_path.write_bytes(img_bytes)
        print(f"  OK: {out_path.name} ({len(img_bytes)//1024} KB)")
        return True
    except Exception as e:
        print(f"  ERROR generating {name}: {e}")
        return False


def main():
    print("=== Generating room backgrounds ===")
    for (name, aspect, prompt) in ROOMS:
        generate_image(name, prompt, aspect, OUT_ROOMS / f"{name}.png")
        time.sleep(1.0)  # rate limit

    print("\n=== Generating character sprites ===")
    for (name, aspect, prompt) in CHARACTERS:
        generate_image(name, prompt, aspect, OUT_CHARS / f"{name}.png")
        time.sleep(1.0)  # rate limit

    print("\nDone.")


if __name__ == "__main__":
    main()
