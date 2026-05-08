#!/usr/bin/env python3
"""
Generate Carnival Row VN pixel art assets via ComfyUI API.
Uses DreamShaper 8 (SD 1.5) for pixel art backgrounds and portraits.

Usage:
    python3 gen_assets_comfy.py [--host localhost] [--port 8188] [--dry-run]
"""
import json, time, uuid, sys, os, urllib.request, urllib.error, argparse
from pathlib import Path

COMFY_HOST = "localhost"
COMFY_PORT = 8188
OUT_DIR     = Path(__file__).parent.parent / "assets" / "generated"

# ─── Asset definitions ───────────────────────────────────────────────────────

NEGATIVE = (
    "blurry, low quality, watermark, signature, modern, 3d render, photo, "
    "realistic, nsfw, text, ui, hud, deformed, ugly, extra limbs"
)

ROOMS = [
    dict(
        id="room_apartment",
        w=512, h=288,
        prompt=(
            "pixel art dark cramped one-room apartment interior, dim flickering candle, "
            "cracked plaster walls, wooden floor, steampunk victorian style, single window "
            "with fog outside, poverty, atmospheric, 16-bit RPG background, dark palette, "
            "Carnival Row setting"
        ),
    ),
    dict(
        id="room_market",
        w=512, h=288,
        prompt=(
            "pixel art bustling open-air market at night, cobblestone street, gas lanterns, "
            "wooden stalls with awnings, fae creatures and humans trading, steampunk edwardian "
            "city, misty atmosphere, 16-bit RPG background, warm lantern glow"
        ),
    ),
    dict(
        id="room_docks",
        w=512, h=288,
        prompt=(
            "pixel art industrial harbor docks at night, fog rolling in, tall warehouses, "
            "moored ships, gas lamp reflections on dark water, crates and rope, steampunk "
            "victorian port city, 16-bit RPG background, dark blue palette"
        ),
    ),
    dict(
        id="room_blackrow",
        w=512, h=288,
        prompt=(
            "pixel art dark cramped alley in the fae ghetto, hanging lanterns, graffiti on "
            "stone walls, narrow buildings leaning overhead, mysterious figures in shadows, "
            "steampunk dark fantasy, 16-bit RPG background, deep shadows, purple tones"
        ),
    ),
    dict(
        id="room_underneath",
        w=512, h=288,
        prompt=(
            "pixel art underground tunnel junction, exposed brick, steam pipes along ceiling, "
            "gas lamps on walls, dark water on floor, old arched ceiling, secret passages, "
            "16-bit RPG dungeon background, dark atmosphere, green-brown tones"
        ),
    ),
    dict(
        id="room_apothecary",
        w=512, h=288,
        prompt=(
            "pixel art apothecary shop interior, wooden shelves lined with glowing vials and "
            "herb bundles, candlelit, mystical sigils on walls, pestle and mortar, steampunk "
            "Victorian magic shop, 16-bit RPG background, warm amber glow"
        ),
    ),
    dict(
        id="room_tetterby",
        w=512, h=288,
        prompt=(
            "pixel art ornate music hall interior, stage with red curtains, gaslit chandeliers, "
            "balcony seating, gothic architecture, victorian theatre, fae performers visible, "
            "16-bit RPG background, gold and crimson palette"
        ),
    ),
    dict(
        id="room_finistere",
        w=512, h=288,
        prompt=(
            "pixel art foggy city street crossing at night, gothic stone buildings, gas lamps, "
            "wet cobblestones reflecting light, a bridge visible in background, steampunk dark "
            "fantasy city, 16-bit RPG background, grey-blue fog palette"
        ),
    ),
    dict(
        id="room_precinct6",
        w=512, h=288,
        prompt=(
            "pixel art police station interior, wooden desks with papers, filing cabinets, "
            "gas lamp on wall, constabulary badge emblem, iron bars visible, victorian law "
            "enforcement office, 16-bit RPG background, muted grey-green palette"
        ),
    ),
]

PORTRAITS = [
    dict(
        id="npc_krill",
        w=128, h=128,
        prompt=(
            "pixel art character portrait, stern male human constable police officer, "
            "dark blue uniform with brass buttons, grim weathered face, short dark hair, "
            "steampunk victorian style, bust portrait, 16-bit RPG NPC sprite"
        ),
    ),
    dict(
        id="npc_torin",
        w=128, h=128,
        prompt=(
            "pixel art character portrait, male critch refugee, insectoid features with "
            "large compound eyes and mandibles, wearing worn work clothes, determined expression, "
            "steampunk dark fantasy, bust portrait, 16-bit RPG NPC sprite"
        ),
    ),
    dict(
        id="npc_verity",
        w=128, h=128,
        prompt=(
            "pixel art character portrait, female pix faerie, black iridescent wings folded, "
            "dark clothing, fierce intelligent expression, silver hair, steampunk dark fantasy, "
            "bust portrait, 16-bit RPG NPC sprite"
        ),
    ),
    dict(
        id="npc_crane",
        w=128, h=128,
        prompt=(
            "pixel art character portrait, large male trow humanoid, grey stone-like skin, "
            "bald, broad jaw, underground dweller clothing, cautious expression, steampunk "
            "dark fantasy, bust portrait, 16-bit RPG NPC sprite"
        ),
    ),
    dict(
        id="npc_aofie",
        w=128, h=128,
        prompt=(
            "pixel art character portrait, female elf apothecary healer, pointed ears, "
            "flowing dark hair with herbs woven in, wise kind expression, apothecary robes, "
            "steampunk dark fantasy, bust portrait, 16-bit RPG NPC sprite"
        ),
    ),
    dict(
        id="npc_tourmaline",
        w=128, h=128,
        prompt=(
            "pixel art character portrait, female pix faerie performer, colorful iridescent "
            "wings spread, stage makeup, sequined costume, joyful theatrical expression, "
            "steampunk cabaret, bust portrait, 16-bit RPG NPC sprite"
        ),
    ),
    dict(
        id="npc_mabel",
        w=128, h=128,
        prompt=(
            "pixel art character portrait, older human woman innkeeper, plump, kind face, "
            "grey-brown hair in a bun, apron over victorian dress, warm maternal expression, "
            "steampunk dark fantasy, bust portrait, 16-bit RPG NPC sprite"
        ),
    ),
    dict(
        id="npc_philo",
        w=128, h=128,
        prompt=(
            "pixel art character portrait, male half-blood inspector detective, half fae "
            "features, stubble, long dark coat, troubled intelligent eyes, steampunk victorian "
            "detective, bust portrait, 16-bit RPG NPC sprite"
        ),
    ),
    dict(
        id="npc_bottom",
        w=128, h=128,
        prompt=(
            "pixel art character portrait, male human police officer, constabulary uniform, "
            "round face, moustache, bureaucratic bored expression, steampunk victorian police, "
            "bust portrait, 16-bit RPG NPC sprite"
        ),
    ),
    dict(
        id="player_mira",
        w=128, h=128,
        prompt=(
            "pixel art character portrait, young female human protagonist, amber-brown skin, "
            "dark brown hair, worn practical clothing, determined hopeful expression, "
            "steampunk dark fantasy city dweller, bust portrait, 16-bit RPG player sprite"
        ),
    ),
    dict(
        id="player_inspector",
        w=128, h=128,
        prompt=(
            "pixel art character portrait, sharp-eyed human detective, long dark coat, "
            "analytical piercing gaze, leather satchel strap visible, steampunk victorian "
            "inspector, bust portrait, 16-bit RPG player sprite, dark tones"
        ),
    ),
    dict(
        id="player_smuggler",
        w=128, h=128,
        prompt=(
            "pixel art character portrait, wiry agile human smuggler, hooded cloak, "
            "quick cunning expression, scar on cheek, multiple pockets, steampunk "
            "dark fantasy thief, bust portrait, 16-bit RPG player sprite"
        ),
    ),
    dict(
        id="player_soldier",
        w=128, h=128,
        prompt=(
            "pixel art character portrait, battle-scarred veteran soldier, military coat "
            "with campaign medals, jaw set hard, thousand-yard stare, steampunk war "
            "veteran, bust portrait, 16-bit RPG player sprite, muted earth tones"
        ),
    ),
    dict(
        id="player_constable",
        w=128, h=128,
        prompt=(
            "pixel art character portrait, uniformed constable officer, dark blue coat "
            "with brass badge, determined honest expression, short practical hair, "
            "steampunk victorian law enforcement, bust portrait, 16-bit RPG player sprite"
        ),
    ),
    dict(
        id="player_mima",
        w=128, h=128,
        prompt=(
            "pixel art character portrait, wise hedge-witch healer woman, herb-woven hair, "
            "layered practical robes, gentle knowing expression, mortar stain on apron, "
            "steampunk dark fantasy herbalist, bust portrait, 16-bit RPG player sprite"
        ),
    ),
    dict(
        id="npc_moonshadow",
        w=128, h=128,
        prompt=(
            "pixel art character portrait, female pix faerie with dark iridescent wings, "
            "black and silver hair, intense suspicious expression, Black Ravens gang "
            "markings, steampunk dark fantasy fae, bust portrait, 16-bit RPG NPC sprite"
        ),
    ),
]

# ─── ComfyUI workflow builder ─────────────────────────────────────────────────

def build_sd15_workflow(prompt: str, negative: str, w: int, h: int, seed: int) -> dict:
    """Standard KSampler workflow for SD1.5 checkpoints (DreamShaper 8)."""
    return {
        "4": {"class_type": "CheckpointLoaderSimple",
               "inputs": {"ckpt_name": "dreamshaper_8.safetensors"}},
        "5": {"class_type": "EmptyLatentImage",
               "inputs": {"width": w, "height": h, "batch_size": 1}},
        "6": {"class_type": "CLIPTextEncode",
               "inputs": {"text": prompt, "clip": ["4", 1]}},
        "7": {"class_type": "CLIPTextEncode",
               "inputs": {"text": negative, "clip": ["4", 1]}},
        "8": {"class_type": "KSampler",
               "inputs": {
                   "model": ["4", 0],
                   "positive": ["6", 0],
                   "negative": ["7", 0],
                   "latent_image": ["5", 0],
                   "seed": seed,
                   "steps": 25,
                   "cfg": 7.0,
                   "sampler_name": "dpm_2_ancestral",
                   "scheduler": "karras",
                   "denoise": 1.0,
               }},
        "9": {"class_type": "VAEDecode",
               "inputs": {"samples": ["8", 0], "vae": ["4", 2]}},
        "10": {"class_type": "SaveImage",
                "inputs": {"images": ["9", 0], "filename_prefix": "carnival_row"}},
    }


# ─── API helpers ──────────────────────────────────────────────────────────────

def api(host, port, method, path, body=None):
    url  = f"http://{host}:{port}{path}"
    data = json.dumps(body).encode() if body else None
    req  = urllib.request.Request(url, data=data,
                                  headers={"Content-Type": "application/json"},
                                  method=method)
    with urllib.request.urlopen(req, timeout=30) as r:
        return json.loads(r.read())


def queue_prompt(host, port, workflow: dict, client_id: str) -> str:
    resp = api(host, port, "POST", "/prompt",
               {"prompt": workflow, "client_id": client_id})
    return resp["prompt_id"]


def wait_for_prompt(host, port, prompt_id: str, timeout=300):
    deadline = time.time() + timeout
    while time.time() < deadline:
        hist = api(host, port, "GET", f"/history/{prompt_id}")
        if prompt_id in hist:
            return hist[prompt_id]
        time.sleep(2)
    raise TimeoutError(f"Prompt {prompt_id} timed out after {timeout}s")


def download_image(host, port, filename: str, subfolder: str, out_path: Path):
    url = f"http://{host}:{port}/view?filename={filename}&subfolder={subfolder}&type=output"
    urllib.request.urlretrieve(url, out_path)


# ─── Main ─────────────────────────────────────────────────────────────────────

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--host",    default=COMFY_HOST)
    parser.add_argument("--port",    type=int, default=COMFY_PORT)
    parser.add_argument("--dry-run", action="store_true")
    parser.add_argument("--only",    help="Only generate asset IDs matching this prefix")
    args = parser.parse_args()

    OUT_DIR.mkdir(parents=True, exist_ok=True)
    client_id = str(uuid.uuid4())

    all_assets = ROOMS + PORTRAITS
    if args.only:
        all_assets = [a for a in all_assets if a["id"].startswith(args.only)]

    print(f"Generating {len(all_assets)} assets → {OUT_DIR}")
    if args.dry_run:
        for a in all_assets:
            print(f"  [dry-run] {a['id']} {a['w']}x{a['h']}")
        return

    for i, asset in enumerate(all_assets):
        out_file = OUT_DIR / f"{asset['id']}.png"
        if out_file.exists():
            print(f"  [{i+1}/{len(all_assets)}] SKIP  {asset['id']} (exists)")
            continue

        seed     = abs(hash(asset["id"])) % (2**31)
        workflow = build_sd15_workflow(
            asset["prompt"], NEGATIVE, asset["w"], asset["h"], seed
        )

        print(f"  [{i+1}/{len(all_assets)}] QUEUE {asset['id']} ({asset['w']}×{asset['h']})…",
              end="", flush=True)

        try:
            pid  = queue_prompt(args.host, args.port, workflow, client_id)
            hist = wait_for_prompt(args.host, args.port, pid)

            # Extract output image info
            outputs = hist.get("outputs", {})
            images  = []
            for node_out in outputs.values():
                images.extend(node_out.get("images", []))

            if not images:
                print(" ERROR: no images in output")
                continue

            img_info = images[0]
            download_image(args.host, args.port,
                           img_info["filename"], img_info.get("subfolder", ""),
                           out_file)
            print(f" DONE → {out_file.name}")

        except Exception as e:
            print(f" ERROR: {e}")
            continue

    print(f"\nAll done. Assets in: {OUT_DIR}")
    print("Next: run 'python3 tools/inject_assets.py' to wire them into Godot scenes.")


if __name__ == "__main__":
    main()
