using System.Collections.Generic;

/// All story dialogue nodes. Static class — no Godot dependencies.
public static class StoryContent
{
    public static Dictionary<string, DialogueNode> BuildData()
    {
        var d = new Dictionary<string, DialogueNode>();

        // ─────────────────────────────────────────────
        // ACT 1 — MIRA'S APARTMENT
        // ─────────────────────────────────────────────

        // Short standalone entry — sets game_started, then EndDialogue so player can walk
        Add(d, new DialogueNode
        {
            Id = "apt_narration",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "The Burgue. Three years since the guns fell silent. Your father's study. The locked drawer, now open. A journal bound in faerie-silk. A map folded sixteen times. Tonight, everything changes.\n\n— Walk to the constable at the door. —",
            SetFlags = new[] { "game_started", "obj:Speak with Constable Krill at the door" }
            // No AutoNext — EndDialogue fires, player can walk
        });

        Add(d, new DialogueNode
        {
            Id = "intro",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "The Burgue. Three years since the guns fell silent. The city smells of coal smoke and cheap hope. In the tenements above Carnival Row, a cartographer's lamp still burns — though the cartographer himself has been dead a fortnight.",
            AutoNext = "intro_2",
            SetFlags = new[] { "game_started" }
        });

        Add(d, new DialogueNode
        {
            Id = "intro_2",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "You are MIRA VANE. Your father's maps lined these walls before you sold them to eat. One drawer remains locked. Tonight, at last, you found the key.",
            AutoNext = "mira_reflects",
            JournalEntry = "Father has been dead fourteen days. The constables said natural causes. I don't believe them.",
            JournalEntryTitle = "Day One"
        });

        Add(d, new DialogueNode
        {
            Id = "mira_reflects",
            Speaker = "Mira",
            Portrait = "mira",
            Text = "He always said a map was a promise. A promise that you could find your way. But he never made a map of where he went in those last months. Or if he did, he hid it well.",
            AutoNext = "find_journal"
        });

        Add(d, new DialogueNode
        {
            Id = "find_journal",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "Inside the locked drawer: a leather journal bound with a cord of woven faerie-silk — iridescent, unmistakably non-human in origin. Your father had no Pix friends. That you knew of.",
            AutoNext = "read_journal_1",
            JournalEntry = "Found a journal in the locked drawer. Bound with faerie-silk. Father had secrets I never suspected.",
            JournalEntryTitle = "The Locked Drawer"
        });

        Add(d, new DialogueNode
        {
            Id = "read_journal_1",
            Speaker = "Aldric (journal)",
            Portrait = "narrator",
            Text = "\"Third month of peace. The Pact agents are still in the city — I can feel them watching. The network held during the siege. Fifty-three souls moved through the Underneath last week alone. If they find the access points, it ends. I have to finish mapping the western branch.\"",
            AutoNext = "read_journal_2"
        });

        Add(d, new DialogueNode
        {
            Id = "read_journal_2",
            Speaker = "Aldric (journal)",
            Portrait = "narrator",
            Text = "\"Verity says I worry too much. She's probably right. But she didn't see what I saw in Anoun before the retreat. I made a promise when we built the first tunnel. I intend to keep it. God help me, I intend to keep it.\"",
            AutoNext = "find_map",
            JournalEntry = "Father wrote of a network — tunnels beneath The Burgue. A woman named Verity. Fifty-three souls moved through something called the Underneath. What did he build?",
            JournalEntryTitle = "Father's Journal"
        });

        Add(d, new DialogueNode
        {
            Id = "find_map",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "Behind the journal's back cover, folded sixteen times into a square no bigger than a playing card: a map. The Burgue rendered in your father's precise hand — but this is not the city above. These are tunnels. Dozens of them, stretching under every ward, connecting every ghetto.",
            AutoNext = "map_examine",
            SetFlags = new[] { "has_map" }
        });

        Add(d, new DialogueNode
        {
            Id = "map_examine",
            Speaker = "Mira",
            Portrait = "mira",
            Text = "This took years. This took... God, Papa. You spent your whole career making the city legible to people who wanted to own it. And the whole time you were drawing a second city underneath it. A city for everyone else.",
            AutoNext = "krill_knock"
        });

        Add(d, new DialogueNode
        {
            Id = "krill_knock",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "Three sharp knocks at the door. Then: \"Constabulary. Miss Vane? I'm told you're the cartographer's daughter.\"",
            AutoNext = "krill_intro"
        });

        Add(d, new DialogueNode
        {
            Id = "krill_intro",
            Speaker = "Krill",
            Portrait = "krill",
            Text = "Constable Lena Krill. Forgive the hour. I've been assigned to your father's case — the official cause of death was heart failure, but some details don't sit right with me. May I come in?",
            AutoNext = "krill_questions"
        });

        Add(d, new DialogueNode
        {
            Id = "krill_questions",
            Speaker = "Krill",
            Portrait = "krill",
            Text = "He was found in the Docklands ward at four in the morning. Not a place a mapmaker normally works at that hour. Did he ever mention going there? Did he have contacts among the non-human communities? Friends in the Row?",
            AutoNext = "choice_krill_map"
        });

        Add(d, new DialogueNode
        {
            Id = "choice_krill_map",
            Speaker = "Mira",
            Portrait = "mira",
            Text = "She's watching your hands. She noticed the drawer is open. She doesn't know what you found — but she suspects something exists.",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "Show Krill the map — maybe she can help.",
                    NextId = "map_shown_krill",
                    SetFlags = new[] { "map_shown" },
                    JournalEntry = "I showed Constable Krill the map. She seemed... genuinely surprised by it. She took it 'as evidence.' I hope that was the right call.",
                    JournalEntryTitle = "A Calculated Risk"
                },
                new DialogueChoice
                {
                    Text = "Hide the map — you don't know if you can trust her.",
                    NextId = "map_hidden_krill",
                    SetFlags = new[] { "map_hidden" },
                    JournalEntry = "I hid the map from Constable Krill. She knows I'm withholding something. The weight of it sits behind my eyes.",
                    JournalEntryTitle = "Keeping Secrets"
                }
            }
        });

        Add(d, new DialogueNode
        {
            Id = "map_shown_krill",
            Speaker = "Krill",
            Portrait = "krill",
            RequireFlag = "map_shown",
            Text = "She unfolds it slowly, her expression shifting from professional neutrality to something more complicated. \"Your father... I had no idea the scope of this. Miss Vane, this is evidence in an open investigation. I'll need to take it. You'll get it back — I promise you that.\"",
            AutoNext = "krill_leaves"
        });

        Add(d, new DialogueNode
        {
            Id = "map_hidden_krill",
            Speaker = "Krill",
            Portrait = "krill",
            RequireFlag = "map_hidden",
            Text = "She holds your gaze for three long seconds. \"If you find anything among his effects — maps, correspondence, records of any kind — contact me immediately. This is a formal request, Miss Vane. The people who may have killed your father are still in this city.\"",
            AutoNext = "krill_leaves"
        });

        Add(d, new DialogueNode
        {
            Id = "krill_leaves",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "She leaves her card on the table and goes. You stand for a long moment in the guttering lamp-light, holding your father's journal, listening to the city breathe below — the cart-wheels, the distant cry of a faerie night-bird, the iron percussion of the works.",
            AutoNext = "act1_end",
            JournalEntry = "Constable Krill gave me her card. She said the people who may have killed Father are still in the city. She is either an ally or she's hunting the same thing I am.",
            JournalEntryTitle = "Krill's Card"
        });

        Add(d, new DialogueNode
        {
            Id = "act1_end",
            Speaker = "Mira",
            Portrait = "mira",
            Text = "The journal mentions a woman named Verity. A Pix. Father said she would be on Carnival Row — she runs a stall near the eastern lamp-post, the one shaped like a crow. Tomorrow, then. I find Verity.",
            SceneChange = "carnival_row",
            SetFlags = new[] { "act1_complete" }
        });

        // ─────────────────────────────────────────────
        // ACT 1 — CARNIVAL ROW MARKET
        // ─────────────────────────────────────────────

        Add(d, new DialogueNode
        {
            Id = "market_arrive",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "Carnival Row by evening. The gas lamps throw amber halos through coal smoke and faerie dust. Humans and Pix and Trow press together at market stalls selling remedies, charms, black-market papers, and steaming food that smells of somewhere else. The Row is alive in a way the rest of the city isn't — desperate, brilliant, unextinguished.\n\n— Find Torin near the corner of Row and Wick. —",
            SetFlags = new[] { "at_carnival_row", "obj:Find Torin in the market" }
        });

        Add(d, new DialogueNode
        {
            Id = "market_torin",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "Near the corner of Row and Wick, two constables have a Trow man pressed against the wall. He's massive — grey-skinned, seven feet of dock-worker muscle — but he has his hands raised, palms out. Patient. Too patient, in the way of someone who has learned patience as a survival skill.",
            AutoNext = "choice_torin"
        });

        Add(d, new DialogueNode
        {
            Id = "choice_torin",
            Speaker = "Constable",
            Portrait = "krill",
            Text = "\"Keep your kind on your own side of the Row. This market doesn't need Trow lingering about.\" The man says nothing. His jaw is tight. He knows what happens if he raises his voice.",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "Step forward. \"He's with me. Is there a problem, Constable?\"",
                    NextId = "torin_helped",
                    SetFlags = new[] { "torin_helped" },
                    JournalEntry = "Intervened when constables harassed a Trow man on the Row. His name is Torin. He was buying food. That's all.",
                    JournalEntryTitle = "The Trow at the Corner"
                },
                new DialogueChoice
                {
                    Text = "Walk past. You can't afford trouble right now.",
                    NextId = "torin_ignored",
                    SetFlags = new[] { "torin_ignored" },
                    JournalEntry = "I walked past when constables harassed a Trow man. He saw me pass. I don't know his name.",
                    JournalEntryTitle = "What I Did Not Do"
                }
            }
        });

        Add(d, new DialogueNode
        {
            Id = "torin_helped",
            Speaker = "Torin",
            Portrait = "torin",
            RequireFlag = "torin_helped",
            Text = "The constables mutter and move off. The Trow man lowers his hands. He studies you with pale, steady eyes. \"That was a risk.\" His voice is granite, low and careful. \"I am Torin. I buy mushrooms here. Same as every evening. Nothing else.\"",
            AutoNext = "torin_helped_2"
        });

        Add(d, new DialogueNode
        {
            Id = "torin_helped_2",
            Speaker = "Torin",
            Portrait = "torin",
            RequireFlag = "torin_helped",
            Text = "\"You are the mapmaker's daughter. I saw you at his memorial — you didn't see me, but I was there. Aldric Vane did something for my people. If you need anything on the docks, ask for me.\" He takes his mushrooms and goes, leaving you standing in the lamp-light.",
            AutoNext = "verity_search"
        });

        Add(d, new DialogueNode
        {
            Id = "torin_ignored",
            Speaker = "Narrator",
            Portrait = "narrator",
            RequireFlag = "torin_ignored",
            Text = "You feel his gaze on your back as you walk. When you glance over your shoulder, the Trow man is watching you with an expression you can't read — not anger, exactly. Something older than anger.",
            AutoNext = "verity_search"
        });

        Add(d, new DialogueNode
        {
            Id = "verity_search",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "The eastern lamp-post shaped like a crow. Your father was always specific. There it is — cast iron, beak pointing east, a stub of glowing gas where the eye would be. Behind it, a stall draped in deep purple cloth hung with dried herbs, little bottles, and something that glows faintly without any light source.",
            AutoNext = "kobold_encounter"
        });

        Add(d, new DialogueNode
        {
            Id = "kobold_encounter",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "A Kobold tends the stall in the absence of its owner — small, leather-dark, with quick amber eyes. It cannot speak, but as you approach it tilts its head, reaches under the counter, and places a small folded card on the table in front of you. It taps the card twice.",
            AutoNext = "kobold_card"
        });

        Add(d, new DialogueNode
        {
            Id = "kobold_card",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "The card reads: \"If you are Aldric's daughter, I am in the alley behind. Come alone. —V\" The Kobold is already gone. They're faster than they look.",
            AutoNext = "verity_alley",
            JournalEntry = "A Kobold at Verity's stall left me a card. She knew Father. She was expecting me. How?",
            JournalEntryTitle = "The Invitation"
        });

        Add(d, new DialogueNode
        {
            Id = "verity_alley",
            Speaker = "Verity",
            Portrait = "verity",
            Text = "The alley behind the Row is narrow and dark. An old Pix woman waits there, barely five feet tall, her wings folded close against her shoulders like a sleeping moth's. Her face is mapped with a hundred years of living. She smells of lavender and something older — stone and deep water.",
            AutoNext = "verity_intro",
            SetFlags = new[] { "met_verity" }
        });

        Add(d, new DialogueNode
        {
            Id = "verity_intro",
            Speaker = "Verity",
            Portrait = "verity",
            Text = "\"You have his eyes. Harder than his were, but the same shape.\" She takes your hands without asking permission, turns them over, examines your palms. \"Cartographer's hands. Good. We have need of cartographers.\" She releases you. \"I am Verity. I was your father's oldest friend in this city. He told you to find me, yes?\"",
            AutoNext = "verity_reveal_1"
        });

        Add(d, new DialogueNode
        {
            Id = "verity_reveal_1",
            Speaker = "Verity",
            Portrait = "verity",
            Text = "\"The Underneath. He told you? The map.\" She watches your face carefully. \"He built it during the war — during the worst of it, when the Pact was burning villages in Anoun and The Burgue was turning refugee ships away. We needed a way to move people without the constabulary knowing. Aldric gave us that.\"",
            AutoNext = "verity_reveal_2"
        });

        Add(d, new DialogueNode
        {
            Id = "verity_reveal_2",
            Speaker = "Verity",
            Portrait = "verity",
            Text = "\"Fifty tunnels. Eleven wards. Every ghetto in the city connected. During the war it moved thousands. Now the war is 'over' —\" her voice curls around the word like smoke \"— but the Pact doesn't stop. They have men in the city. They are finding the access points. Three of our caretakers in the Docklands ward have gone silent.",
            AutoNext = "verity_reveal_3"
        });

        Add(d, new DialogueNode
        {
            Id = "verity_reveal_3",
            Speaker = "Verity",
            Portrait = "verity",
            Text = "\"Your father found out they were onto the Docklands node. He went to check on it himself. And then he was dead.\" She says it plainly, without performance. \"He was murdered, child. And the people who did it are looking for his map.\"",
            AutoNext = "choice_trust_verity",
            JournalEntry = "Verity confirmed it: Father was murdered. The Pact is hunting the network's access points. Three caretakers in the Docklands have gone silent.",
            JournalEntryTitle = "What Verity Told Me"
        });

        Add(d, new DialogueNode
        {
            Id = "choice_trust_verity",
            Speaker = "Mira",
            Portrait = "mira",
            Text = "An old Pix woman in an alley telling you your father was a secret revolutionary who was murdered by a foreign religious faction. This is either the truth or an extraordinary piece of misdirection. Either way — she knows things.",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "\"I trust you. What do you need me to do?\"",
                    NextId = "trust_verity",
                    SetFlags = new[] { "trusts_verity" },
                    JournalEntry = "I told Verity I trust her. I'm not sure I do entirely. But I believe she is telling the truth about Father.",
                    JournalEntryTitle = "Given Trust"
                },
                new DialogueChoice
                {
                    Text = "\"I believe you — but trust takes time. What do you need me to do?\"",
                    NextId = "trust_verity",
                    JournalEntry = "I believe Verity but I held something back. The trust must be earned.",
                    JournalEntryTitle = "Partial Trust"
                }
            }
        });

        Add(d, new DialogueNode
        {
            Id = "trust_verity",
            Speaker = "Verity",
            Portrait = "verity",
            Text = "\"Go to the Docklands. Find the node at Wharf Seven — your father marked it with a tipped anchor on the map. If our caretakers are dead, we need to know. And we need to know if Crane has found the access point.\" She pauses. \"Crane is what the Pact operative calls himself. He is... methodical.\"",
            AutoNext = "verity_farewell"
        });

        Add(d, new DialogueNode
        {
            Id = "verity_farewell",
            Speaker = "Verity",
            Portrait = "verity",
            Text = "\"Be careful with the map. Your father made one copy. If it falls into Pact hands, every access point in the city becomes a death trap overnight.\" She presses something cold into your palm: a small key on a braided cord. \"For the node door, if it's still standing. Go.\"",
            AutoNext = "act1_row_end",
            JournalEntry = "Verity gave me a key. I need to check the Docklands — Wharf Seven. The Pact operative is called Crane. Father made only one copy of the map.",
            JournalEntryTitle = "Verity's Task"
        });

        Add(d, new DialogueNode
        {
            Id = "act1_row_end",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "You leave the Row the way you came, through the press of bodies and amber light. The city hums around you like a machine that doesn't know it's broken. Somewhere below your feet, in the dark, there are tunnels.",
            SceneChange = "docklands",
            SetFlags = new[] { "act1_row_complete" }
        });

        // ─────────────────────────────────────────────
        // ACT 2 — THE DOCKLANDS
        // ─────────────────────────────────────────────

        Add(d, new DialogueNode
        {
            Id = "dock_arrive",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "Dawn. The Docklands smell of salt and machine oil and something rotting that nobody ever traces to its source. The Crumble River is pewter under low cloud. Cranes stand like iron herons along the wharf. The workers come in all shapes and kinds here — this is one of the few places in the city where a Trow can find honest labour.\n\n— Find Torin among the dock workers. —",
            SetFlags = new[] { "at_docklands", "obj:Find Torin among the dock workers" }
        });

        Add(d, new DialogueNode
        {
            Id = "dock_torin_check",
            Speaker = "Narrator",
            Portrait = "narrator",
            RequireFlag = "torin_helped",
            FallbackId = "dock_torin_cold",
            Text = "You spot Torin at the far end of the wharf, unloading crates with two other Trow. He sees you and pauses. Then nods — the barest acknowledgment — and hands off his load to the others.",
            AutoNext = "torin_ally_meet"
        });

        Add(d, new DialogueNode
        {
            Id = "torin_ally_meet",
            Speaker = "Torin",
            Portrait = "torin",
            RequireFlag = "torin_helped",
            Text = "\"Mapmaker's daughter. On the docks at dawn.\" He wipes his hands on a cloth, unhurried. \"Verity sent you?\" He doesn't wait for your answer. \"Wharf Seven. I know the node. Come — I'll take you myself. It's safer with two.\"",
            AutoNext = "dock_walk_ally"
        });

        Add(d, new DialogueNode
        {
            Id = "dock_walk_ally",
            Speaker = "Torin",
            Portrait = "torin",
            RequireFlag = "torin_helped",
            Text = "\"My mother came through the Underneath during the Anoun evacuation. Forty-three hours in the tunnels with two hundred others. Your father guided them through personally. She said he sang to keep spirits up.\" He lets a beat pass. \"He had a terrible voice, she said. But he sang anyway.\"",
            AutoNext = "wharf_seven"
        });

        Add(d, new DialogueNode
        {
            Id = "dock_torin_cold",
            Speaker = "Narrator",
            Portrait = "narrator",
            RequireFlag = "torin_ignored",
            Text = "You find Torin among the dock workers. He's seen you first — his eyes follow you as you approach. When you get close, he doesn't greet you. He just waits.",
            AutoNext = "torin_cold_meet"
        });

        Add(d, new DialogueNode
        {
            Id = "torin_cold_meet",
            Speaker = "Torin",
            Portrait = "torin",
            RequireFlag = "torin_ignored",
            Text = "\"You walked past me last night.\" Not an accusation — a fact, placed like a stone between you. \"Verity sent you here. So I will take you to the node. But understand: I do this for the network. Not for you.\"",
            AutoNext = "wharf_seven"
        });

        Add(d, new DialogueNode
        {
            Id = "wharf_seven",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "Wharf Seven is at the far end of the working docks, past the ship-breaking yards. There's a warehouse, abandoned-looking, with a bricked-up ground floor. Except the door your father's key fits isn't bricked up. It's hidden behind a rusted crane chassis — you'd walk right past it unless you were looking.",
            AutoNext = "node_found"
        });

        Add(d, new DialogueNode
        {
            Id = "node_found",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "The key fits. The door swings open onto a smell of turned earth and damp stone. Steps descend. A lantern hangs on the inside hook — you light it. Then you see what's at the bottom of the stairs.",
            AutoNext = "node_raided",
            JournalEntry = "The Wharf Seven node. The door was intact — the key still worked. But inside...",
            JournalEntryTitle = "Wharf Seven"
        });

        Add(d, new DialogueNode
        {
            Id = "node_raided",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "Two bodies. A Pix man and a human woman, both caretakers — you recognize the symbol your father drew in the journal's margin, the tipped anchor, stitched into their coat lapels. They've been here at least three days. The node chamber has been searched: supply caches upended, the tunnel markings partially scratched off the walls.",
            AutoNext = "torin_shaken",
            SetFlags = new[] { "node_raided" },
            JournalEntry = "Declan Fry and Marta Orr — two caretakers, dead. The node has been searched but not collapsed. Crane was looking for something specific.",
            JournalEntryTitle = "The Dead at Wharf Seven"
        });

        Add(d, new DialogueNode
        {
            Id = "torin_shaken",
            Speaker = "Torin",
            Portrait = "torin",
            Text = "He kneels beside the Pix caretaker, not touching, just near. After a long moment: \"Declan used to argue with me about load capacities. He always thought I overestimated what the tunnels could carry.\" Another silence. \"He was right.\"",
            AutoNext = "pact_evidence"
        });

        Add(d, new DialogueNode
        {
            Id = "pact_evidence",
            Speaker = "Mira",
            Portrait = "mira",
            Text = "On the wall, scratched deep into the stone: a stylized sun, eight rays, circled. The Pact's symbol. They were here, they killed, and they weren't afraid to sign their work. Either they're confident they won't be caught, or this is a message.",
            AutoNext = "crane_glimpse",
            JournalEntry = "Pact symbol carved into the node wall. They wanted us to find it. This is a message: we know about your network and we are not afraid.",
            JournalEntryTitle = "The Pact's Mark"
        });

        Add(d, new DialogueNode
        {
            Id = "crane_glimpse",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "Movement at the tunnel entrance — a figure, briefly lit by your lantern: slim, dark coat, a face you don't know but will not forget. Still. Watching. Then the darkness closes and he's gone. The sound of retreating footsteps — unhurried.",
            AutoNext = "choice_pursue_crane"
        });

        Add(d, new DialogueNode
        {
            Id = "choice_pursue_crane",
            Speaker = "Mira",
            Portrait = "mira",
            Text = "He wanted you to see him. This was deliberate. In your hand: the map. In the tunnel: a man who killed two people and left a signature.",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "Follow him into the tunnels.",
                    NextId = "crane_chase",
                    SetFlags = new[] { "pursued_crane" },
                    JournalEntry = "I followed Crane into the tunnels. I shouldn't have. But I needed to see his face clearly.",
                    JournalEntryTitle = "The Chase"
                },
                new DialogueChoice
                {
                    Text = "Let him go. Warn Verity first.",
                    NextId = "crane_lost",
                    SetFlags = new[] { "crane_escaped" }
                }
            }
        });

        Add(d, new DialogueNode
        {
            Id = "crane_chase",
            Speaker = "Crane",
            Portrait = "crane",
            RequireFlag = "pursued_crane",
            Text = "You round a corner and he's there, standing still, lantern in hand, as if he'd been waiting. He is younger than you expected. Composed. \"The daughter. Aldric spoke of you, near the end.\" His accent is Pact — southern educated. \"He was brave. Stubborn. It cost him. I hope you'll be wiser.\"",
            AutoNext = "crane_warning"
        });

        Add(d, new DialogueNode
        {
            Id = "crane_warning",
            Speaker = "Crane",
            Portrait = "crane",
            RequireFlag = "pursued_crane",
            Text = "\"The Underneath was built on a lie. That humans and fae can share a city, share a future. They cannot. History is a long proof of that.\" He takes a step back into the dark. \"Give me the map and go home, Miss Vane. What's below this city is not your inheritance. It's a wound that hasn't closed.\"",
            AutoNext = "crane_vanishes"
        });

        Add(d, new DialogueNode
        {
            Id = "crane_vanishes",
            Speaker = "Narrator",
            Portrait = "narrator",
            RequireFlag = "pursued_crane",
            Text = "He steps around a corner and is gone. You search for twenty minutes before giving up. The tunnels are his territory now, not yours. But you have his face. You have his voice. You know what he believes.",
            AutoNext = "dock_resolution",
            SetFlags = new[] { "met_crane" }
        });

        Add(d, new DialogueNode
        {
            Id = "crane_lost",
            Speaker = "Narrator",
            Portrait = "narrator",
            RequireFlag = "crane_escaped",
            Text = "You hear his footsteps fade and then — nothing. The tunnels swallow sound like water. He's gone. But he chose to let you see him, which means he'll be back. He wants something from you specifically.",
            AutoNext = "dock_resolution"
        });

        Add(d, new DialogueNode
        {
            Id = "dock_resolution",
            Speaker = "Torin",
            Portrait = "torin",
            Text = "\"We need to warn the Black Row community. If Crane has found the Docklands node, the other nodes are at risk. The people who use those tunnels — Verity's people, my people — they need to know.\"",
            AutoNext = "act2_dock_end",
            JournalEntry = "Torin is right. We need to warn the Row. If the Pact is hunting the nodes systematically, every safe house could become a trap.",
            JournalEntryTitle = "Warning the Row"
        });

        Add(d, new DialogueNode
        {
            Id = "act2_dock_end",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "You leave the way you came — the key, the door, the grey river, the morning. Torin walks beside you, and for the first time in a fortnight you feel like you are not walking in circles. You know where the danger is. Now you need to know if you can stop it.",
            SceneChange = "black_row",
            SetFlags = new[] { "act2_dock_complete" }
        });

        // ─────────────────────────────────────────────
        // ACT 2 — THE BLACK ROW
        // ─────────────────────────────────────────────

        Add(d, new DialogueNode
        {
            Id = "blackrow_arrive",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "The Black Row. Not Carnival Row — that's the market strip, the tourist edge. The Black Row is three streets deeper, where the buildings list like tired men, where seven families share what was built for one, where children with wings too weak to carry them play in the mud between tenements. The city the official maps don't show.\n\n— Find Verity. —",
            SetFlags = new[] { "at_black_row", "obj:Find Verity in Black Row" }
        });

        Add(d, new DialogueNode
        {
            Id = "verity_blackrow",
            Speaker = "Verity",
            Portrait = "verity",
            Text = "Verity is in a small room above a tanner's workshop. The smell is awful. The room is full: two young Pix mothers, an elderly Trow woman, three children of various ages and species. Verity sees your face and reads it. \"Wharf Seven.\" A statement, not a question. \"Both of them?\"",
            AutoNext = "verity_grief"
        });

        Add(d, new DialogueNode
        {
            Id = "verity_grief",
            Speaker = "Verity",
            Portrait = "verity",
            Text = "\"Declan's family has lived under The Burgue for three generations. His grandmother was part of the first tunnels, during the first migration. He would not want this to end.\" She straightens. She doesn't weep — she has gone somewhere past weeping. \"What did you see?\"",
            AutoNext = "mira_reports"
        });

        Add(d, new DialogueNode
        {
            Id = "mira_reports",
            Speaker = "Mira",
            Portrait = "mira",
            Text = "You tell her everything: the raided node, the Pact symbol, Crane's face and voice. When you finish she is quiet for a long time. In the corner, one of the children has fallen asleep against the wall, wings spread unconsciously, taking up twice the space her small body warrants.",
            AutoNext = "verity_war_story"
        });

        Add(d, new DialogueNode
        {
            Id = "verity_war_story",
            Speaker = "Verity",
            Portrait = "verity",
            Text = "\"I am two hundred and sixteen years old. I have watched four wars. I have watched the Pact burn three cities in the name of 'necessary order.' Each time, they tell you there is a logic to it. A natural hierarchy. The hierarchy that puts them at the top and everyone else in the mud.\"",
            AutoNext = "verity_hope"
        });

        Add(d, new DialogueNode
        {
            Id = "verity_hope",
            Speaker = "Verity",
            Portrait = "verity",
            Text = "\"But I have also watched things grow in the mud. Your father was not Pix, not Trow, not Kobold — he was human, Republic-born, comfortable. He didn't have to build anything. He chose to.\" She looks at you steadily. \"His daughter is here in the Black Row asking how to fight. That is not nothing.\"",
            AutoNext = "choice_community"
        });

        Add(d, new DialogueNode
        {
            Id = "choice_community",
            Speaker = "Mira",
            Portrait = "mira",
            Text = "The people in this room don't know what you know. They don't know the network is compromised. They could leave — find other routes, go to ground. Or you could tell them everything and let the community decide together.",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "Tell the community everything — they have the right to know.",
                    NextId = "community_told",
                    SetFlags = new[] { "community_informed" },
                    JournalEntry = "I told the community about the network's compromise and Crane's investigation. The room became very still. Then everyone started talking at once.",
                    JournalEntryTitle = "Telling the Truth"
                },
                new DialogueChoice
                {
                    Text = "Keep it between Verity, Torin, and you — fewer people knowing means fewer people at risk.",
                    NextId = "community_secret",
                    SetFlags = new[] { "community_kept_secret" },
                    JournalEntry = "I kept the information restricted. Verity gave me a look I couldn't read. I told myself I was protecting them.",
                    JournalEntryTitle = "The Weight of Secrets"
                }
            }
        });

        Add(d, new DialogueNode
        {
            Id = "community_told",
            Speaker = "Pix Mother",
            Portrait = "narrator",
            RequireFlag = "community_informed",
            Text = "One of the young mothers — her name is Sable, you learn — speaks first. \"If the nodes are being hunted, we have weeks, not months. My sister's family uses the Row Two node to move supplies. We need a new route. Or we need to fight.\" The room agrees with her. The children wake up.",
            AutoNext = "krill_arrives"
        });

        Add(d, new DialogueNode
        {
            Id = "community_secret",
            Speaker = "Verity",
            Portrait = "verity",
            RequireFlag = "community_kept_secret",
            Text = "\"You have your father's caution.\" Verity says it carefully, so you can't tell if it's a compliment. \"And his same blind spot. Aldric always thought he could protect us by deciding what we were allowed to know. We are not china, child. We do not shatter at the truth.\"",
            AutoNext = "krill_arrives"
        });

        Add(d, new DialogueNode
        {
            Id = "krill_arrives",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "The door opens without a knock. Constable Krill fills the frame — out of uniform, a plain coat, no badge visible. She looks at the room, at you, at Verity. She raises her hands, slowly. \"I'm not here officially. Verity, I'd have sent word but I was followed from the precinct. They know I'm looking at the Vane case.\"",
            AutoNext = "krill_reveals"
        });

        Add(d, new DialogueNode
        {
            Id = "krill_reveals",
            Speaker = "Krill",
            Portrait = "krill",
            Text = "\"My mother came through the Underneath in '28. I was four years old. I didn't know what it was until I was twelve and she told me.\" She looks at Mira. \"I've spent six years in the constabulary waiting for a chance to do something useful. When Aldric Vane died and I was assigned the case, I knew.\"",
            AutoNext = "krill_offer"
        });

        Add(d, new DialogueNode
        {
            Id = "krill_offer",
            Speaker = "Krill",
            Portrait = "krill",
            Text = "\"Crane's real name is Seban Orach. Pact Ministry of Cultural Continuity — which means intelligence.\" She places a dossier on the table. \"He has a team of three. They're planning to collapse the main Underneath hub — the central junction that connects all eleven nodes. If that goes, the whole network falls.\"",
            AutoNext = "choice_krill_alliance",
            JournalEntry = "Krill's mother survived through the Underneath. She's been waiting years to help. Crane is Seban Orach, Pact intelligence. He plans to collapse the central junction.",
            JournalEntryTitle = "Krill's Truth"
        });

        Add(d, new DialogueNode
        {
            Id = "choice_krill_alliance",
            Speaker = "Mira",
            Portrait = "mira",
            Text = "Krill has a team, access to constabulary resources, and a personal stake in the network's survival. She's also an arm of the same institution that has been oppressing everyone in this room for decades.",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "Ally with Krill — her resources could stop Crane.",
                    NextId = "krill_allied",
                    SetFlags = new[] { "krill_ally" },
                    JournalEntry = "Allied with Krill. Verity's face was complicated. Torin said nothing. I hope I'm right.",
                    JournalEntryTitle = "The Alliance"
                },
                new DialogueChoice
                {
                    Text = "Refuse Krill's official involvement — this stays inside the community.",
                    NextId = "krill_refused",
                    SetFlags = new[] { "krill_refused" }
                },
                new DialogueChoice
                {
                    Text = "Work with Krill — but as a private person, not as constabulary.",
                    NextId = "krill_persuaded",
                    FailNextId = "krill_refused",
                    RequireSkill = "Persuasion",
                    SkillCheckDifficulty = "Trained",
                    SetFlags = new[] { "krill_ally", "krill_unofficial" },
                    JournalEntry = "Persuaded Krill to act outside her official capacity. Verity accepted this. 'What you are asking her to risk,' Verity said quietly, 'is the same thing we risk every day.' Krill took that without argument.",
                    JournalEntryTitle = "The Unofficial Bargain"
                }
            }
        });

        Add(d, new DialogueNode
        {
            Id = "krill_persuaded",
            Speaker = "Krill",
            Portrait = "krill",
            RequireFlag = "krill_unofficial",
            Text = "She is quiet for a moment. Then: \"As a private citizen I have no authority, no backup, and no protection if this goes wrong.\" A beat. \"But I also have no obligation to file a report afterward.\" She removes her badge and puts it in her pocket. \"Private citizen Krill. Tell me what you need.\"",
            AutoNext = "krill_allied"
        });

        Add(d, new DialogueNode
        {
            Id = "krill_allied",
            Speaker = "Verity",
            Portrait = "verity",
            RequireFlag = "krill_ally",
            Text = "\"I have disagreed with constables my entire life.\" Verity looks at Krill for a long moment. \"But I have lived long enough to know that the correct tool for the problem is not always the one I prefer.\" She nods, once. \"We work together. With conditions.\"",
            AutoNext = "underground_plan"
        });

        Add(d, new DialogueNode
        {
            Id = "krill_refused",
            Speaker = "Krill",
            Portrait = "krill",
            RequireFlag = "krill_refused",
            Text = "She doesn't argue. \"Alright. Then I'll do what I can from outside.\" She leaves the dossier. \"The central junction is beneath Blackthorn Alley — there's a coal cellar entrance, second door from the north end. It's on the map.\" She goes. The room is quieter without her.",
            AutoNext = "underground_plan"
        });

        Add(d, new DialogueNode
        {
            Id = "underground_plan",
            Speaker = "Torin",
            Portrait = "torin",
            Text = "\"The central junction. If we can get there before Crane's team, we can seal the approach tunnels — it would take them weeks to find another way in.\" He looks at the map in your hands. \"But we need the map. Crane knows the network exists. We cannot let him have the full layout.\"",
            AutoNext = "act2_end"
        });

        Add(d, new DialogueNode
        {
            Id = "act2_end",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "That night, you sleep on the floor of Verity's room among refugees and hope and the smell of the tanner's. In the morning, there is nowhere left to go but down.",
            SceneChange = "underneath",
            SetFlags = new[] { "act2_complete" }
        });

        // ─────────────────────────────────────────────
        // ACT 3 — THE UNDERNEATH
        // ─────────────────────────────────────────────

        Add(d, new DialogueNode
        {
            Id = "underneath_enter",
            Speaker = "Narrator",
            Portrait = "narrator",
            RequireFlag = "has_map",
            FallbackId = "underneath_enter_general",
            Text = "The Underneath. You descend through the coal cellar in Blackthorn Alley, through layers of foundation and filled-in basements, into something that feels older than the city above it. The tunnels are bricked, careful, precisely built — not a mining dig but an act of architecture. Your father made something beautiful down here.",
            AutoNext = "underneath_atmosphere",
            SetFlags = new[] { "at_underneath", "obj:Find Crane at the junction" }
        });

        Add(d, new DialogueNode
        {
            Id = "underneath_enter_general",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "The Underneath. You descend through the coal cellar in Blackthorn Alley, through layers of foundation and filled-in basements, into something that feels older than the city above it. The tunnels are bricked, careful, precisely built — not a mining dig but an act of sustained intention. Someone built this for people the city chose to forget.",
            AutoNext = "underneath_atmosphere",
            SetFlags = new[] { "at_underneath", "obj:Find Crane at the junction" }
        });

        Add(d, new DialogueNode
        {
            Id = "underneath_atmosphere",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "At intervals, amber lanterns hang on iron hooks — the same style as the one at Verity's stall. Someone has been maintaining these. The walls bear markings: direction signs in Pix script, Trow pictographs, human letters, Kobold touch-marks. Every language in the city, mapped onto stone.",
            AutoNext = "underneath_lore_check"
        });

        Add(d, new DialogueNode
        {
            Id = "underneath_lore_check",
            Speaker = "Narrator",
            Portrait = "narrator",
            RequireFlag = "aofie_lore_known",
            FallbackId = "underneath_torin_or_alone",
            Text = "The Pix script on the walls is old — older than the city above by two centuries. You can read it. Warning signs: 'strangers came south junction,' 'tread soft,' 'lights in the crow passage.' Recent. Someone has been using the old script as a live warning system — the network is already alerted, already watching. You are not walking into an ambush. You are walking into a coordinated defense.",
            AutoNext = "underneath_torin_or_alone",
            SetFlags = new[] { "underneath_lore_read" },
            JournalEntry = "Read the old Pix warning signs in the Underneath walls — recent markings warning of intruders in the south junction. The network is already active and defending. We are not alone down here.",
            JournalEntryTitle = "The Warning Walls"
        });

        Add(d, new DialogueNode
        {
            Id = "underneath_torin_or_alone",
            Speaker = "Narrator",
            Portrait = "narrator",
            RequireFlag = "torin_helped",
            FallbackId = "underneath_alone",
            Text = "Torin walks ahead of you, his bulk somehow fitting the tunnels perfectly — like he was built for this space. \"My people used to live underground, in the northern mountains. Before the expansion. Before the wars.\" He runs a hand along the wall. \"Your father used Trow construction methods here. He must have had help.\"\n\n— Follow the tunnels to the central junction. —"
        });

        Add(d, new DialogueNode
        {
            Id = "underneath_alone",
            Speaker = "Mira",
            Portrait = "mira",
            RequireNotFlag = "torin_helped",
            Text = "You move through the tunnels using the map. Your father's handwriting guides you: 'Step up here — uneven stone.' 'Lamp check: should burn blue if the air is good.' 'Mind your head at the crow junction.' You feel, impossibly, like he's with you.\n\n— Follow the tunnels to the central junction. —"
        });

        Add(d, new DialogueNode
        {
            Id = "underneath_junction",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "The central junction opens into a chamber larger than any room in any house in the Black Row — a vaulted underground space, perhaps sixty feet across, where eleven tunnels converge. At the center: a dry fountain, ornamental, carved with faces of every race in the city. Never filled with water. Never needed to be.",
            AutoNext = "crane_confrontation",
            JournalEntry = "The central junction. Father designed this. A city below the city, built by everyone for everyone. I understand now why Crane wants to destroy it.",
            JournalEntryTitle = "The Heart of the Underneath"
        });

        Add(d, new DialogueNode
        {
            Id = "crane_confrontation",
            Speaker = "Crane",
            Portrait = "crane",
            Text = "He's already here. Three Pact agents with him — but their detonation equipment is still in cases, not yet placed. They're as surprised to see you as you are to see them. Crane, however, is not surprised. He looks at the map in your hand and something in his expression is almost respectful.",
            AutoNext = "crane_ideologue",
            SetFlags = new[] { "confronted_crane" }
        });

        Add(d, new DialogueNode
        {
            Id = "crane_ideologue",
            Speaker = "Crane",
            Portrait = "crane",
            Text = "\"I don't want anyone to die today.\" He means it, you realize — he's not performing. \"But this place is a fiction. A beautiful, well-intentioned fiction. The war is not over. The Pact will not stop. And every person who takes shelter down here is delaying the reckoning that has to come.\"",
            AutoNext = "crane_ideologue_2"
        });

        Add(d, new DialogueNode
        {
            Id = "crane_ideologue_2",
            Speaker = "Crane",
            Portrait = "crane",
            Text = "\"Separate and honest is more humane than mixed and pretending. Your father's map is a kindness that prolongs suffering. Give it to me. I will ensure the tunnels are sealed without casualties. The people above will adapt — they always do. They just need the false option removed.\"",
            AutoNext = "mira_responds"
        });

        Add(d, new DialogueNode
        {
            Id = "mira_responds",
            Speaker = "Mira",
            Portrait = "mira",
            Text = "\"You killed my father.\" You say it to hear how it sounds. It sounds like what it is. \"You killed two caretakers in the Docklands. You're describing charity. You're committing murder and calling it mercy.\"",
            AutoNext = "crane_ultimatum"
        });

        Add(d, new DialogueNode
        {
            Id = "crane_ultimatum",
            Speaker = "Crane",
            Portrait = "crane",
            Text = "\"The map. Or we place the charges and collapse this chamber, tunnels and all, tonight. Your allies cannot stop three trained agents — and you know it.\" He steps forward. \"This does not have to be a moment of tragedy. It can be a moment of clarity. Give me the map.\"",
            AutoNext = "final_choice"
        });

        Add(d, new DialogueNode
        {
            Id = "final_choice",
            Speaker = "Mira",
            Portrait = "mira",
            Text = "You hold the map. Your father's life work. The network he built and died for. In this chamber, everything converges.",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "Destroy the map — let it burn. Neither Crane nor anyone else gets it.",
                    NextId = "choice_destroy",
                    SetFlags = new[] { "map_destroyed" },
                    JournalEntry = "I burned the map. The only copy. Nobody gets to use it as a weapon — not Crane, not anyone. The tunnels will have to live by memory now.",
                    JournalEntryTitle = "The Fire"
                },
                new DialogueChoice
                {
                    Text = "Give the map to the community — to Verity and Torin, to be shared freely.",
                    NextId = "choice_community_map",
                    SetFlags = new[] { "map_to_community" },
                    JournalEntry = "I gave the map to Verity. The community's map. The way it was meant to be — not a secret, not a weapon, but a shared inheritance.",
                    JournalEntryTitle = "The Gift"
                },
                new DialogueChoice
                {
                    Text = "Hand the map to Krill for official protection, if she's here.",
                    NextId = "epilogue_krill_arrives",
                    SetFlags = new[] { "map_to_krill" },
                    RequireFlag = "krill_ally",
                    JournalEntry = "I gave the map to Krill. The law protects it now. What that means for the people who need it, I'm not sure.",
                    JournalEntryTitle = "Legal Protection"
                }
            }
        });

        // Epilogue A — Map destroyed
        Add(d, new DialogueNode
        {
            Id = "choice_destroy",
            Speaker = "Narrator",
            Portrait = "narrator",
            RequireFlag = "map_destroyed",
            Text = "You take out a match. The map burns quickly — your father's precise lines becoming light becoming smoke. Crane watches and his certainty falters for just a moment. Without the map, he cannot be sure which tunnels to collapse without destroying the wrong foundations. His agents exchange uncertain looks.",
            AutoNext = "epilogue_a"
        });

        Add(d, new DialogueNode
        {
            Id = "epilogue_a",
            Speaker = "Crane",
            Portrait = "crane",
            RequireFlag = "map_destroyed",
            Text = "\"This changes nothing. We'll find the nodes eventually.\" But he withdraws. The charges stay in their cases. For now. When he's gone, Torin lifts a stone from the fountain's base and reveals a second, handwritten copy — partial, in Verity's hand. Your father wasn't the only mapmaker here.",
            AutoNext = "epilogue_a_end"
        });

        Add(d, new DialogueNode
        {
            Id = "epilogue_a_end",
            Speaker = "Mira",
            Portrait = "mira",
            RequireFlag = "map_destroyed",
            Text = "The Underneath survives. Incomplete, vulnerable, its full map existing only in the memories of the people who use it. It's not the same. It might be enough. You learn to find your way by memory — the way your father learned to find his way in the dark: one careful step, then the next.",
            AutoNext = "final_monologue"
        });

        // Epilogue B — Map to community
        Add(d, new DialogueNode
        {
            Id = "choice_community_map",
            Speaker = "Verity",
            Portrait = "verity",
            RequireFlag = "map_to_community",
            Text = "You hand the map to Verity. She takes it with both hands, the way you'd receive something sacred. \"Every child who comes through here should know it exists,\" she says. Crane sees what's happening and moves — but Torin is faster, placing himself between Crane's team and Verity with a calm that is not the absence of anger.",
            AutoNext = "epilogue_b"
        });

        Add(d, new DialogueNode
        {
            Id = "epilogue_b",
            Speaker = "Narrator",
            Portrait = "narrator",
            RequireFlag = "map_to_community",
            Text = "Crane retreats. A shared map shared openly is harder to suppress than a secret — too many hands, too many copies once the word spreads. In the months that follow, three more Underneath networks are founded in other cities, built by people who heard what was possible in The Burgue.",
            AutoNext = "epilogue_b_end"
        });

        Add(d, new DialogueNode
        {
            Id = "epilogue_b_end",
            Speaker = "Mira",
            Portrait = "mira",
            RequireFlag = "map_to_community",
            Text = "The network is no longer a secret. That makes it fragile in new ways and strong in ways your father never imagined. You become its official cartographer — updating the map as routes change, adding new paths, translating your father's private promise into public document. It's dangerous work. You choose it anyway.",
            AutoNext = "final_monologue"
        });

        // Epilogue C — Map to Krill
        Add(d, new DialogueNode
        {
            Id = "epilogue_krill_arrives",
            Speaker = "Krill",
            Portrait = "krill",
            RequireFlag = "map_to_krill",
            Text = "Krill steps forward from the tunnel where she's been holding position — she came after all. She takes the map, holds up her badge toward Crane's team. \"Constabulary evidence in a murder investigation. The network described in this document is now under official protection, pending inquiry. Stand down or I arrest you all.\"",
            AutoNext = "epilogue_c"
        });

        Add(d, new DialogueNode
        {
            Id = "epilogue_c",
            Speaker = "Narrator",
            Portrait = "narrator",
            RequireFlag = "map_to_krill",
            Text = "Crane is arrested. His team disperses. The Underneath is declared a protected historical site — which means it's safe and officially managed, which means it's also policed. Some routes become unavailable. Others are legitimised. It is a compromise that satisfies no one entirely and keeps most people alive.",
            AutoNext = "epilogue_c_end"
        });

        Add(d, new DialogueNode
        {
            Id = "epilogue_c_end",
            Speaker = "Mira",
            Portrait = "mira",
            RequireFlag = "map_to_krill",
            Text = "Krill is promoted. The Underneath becomes a political argument. Verity says: \"Your father would have had opinions.\" You think she's right. So do you. But the tunnels are still there, still moving people, still connecting the city's hidden parts. In the end, that is what he built it for.",
            AutoNext = "final_monologue"
        });

        // ─── FINAL MONOLOGUE — dispatches by archetype path ───
        // Chain: smuggler_path → faerie_path → soldier_path → mima_path → Mira default
        Add(d, new DialogueNode
        {
            Id = "final_monologue",
            Speaker = "Narrator",
            Portrait = "smuggler",
            RequireFlag = "smuggler_path",
            FallbackId = "final_monologue_check_faerie",
            Text = "Senna is buried in the ground of a city that did not want her. Sireen's people reached the safehouse. The disc is still in your pocket — a sun in eight rays, someone's old religion turned into someone else's excuse for murder. You put it in the fountain before you leave the Underneath. Let the water have it.",
            AutoNext = "final_monologue_smuggler_2"
        });

        Add(d, new DialogueNode
        {
            Id = "final_monologue_smuggler_2",
            Speaker = "Narrator",
            Portrait = "smuggler",
            Text = "The route still runs. Different pick-up point, different drop. Sireen sends you a coded letter six weeks later — three sentences, no names. She made it. They all made it. The pay is still terrible. The risks are still exceptional. You do it anyway.",
            AutoNext = "faction_epilogue"
        });

        Add(d, new DialogueNode
        {
            Id = "final_monologue_check_faerie",
            Speaker = "Narrator",
            Portrait = "smuggler",
            RequireFlag = "faerie_path",
            FallbackId = "final_monologue_check_soldier",
            Text = "Your wings are still clipped at the permit office's insistence — that hasn't changed. What changed is the map. You knew the building. The street. The ward. Now you know the city underneath it: the tunnels your neighbors move through, the doors that open for the people the Burgue pretends aren't there.",
            AutoNext = "final_monologue_faerie_2"
        });

        Add(d, new DialogueNode
        {
            Id = "final_monologue_faerie_2",
            Speaker = "Narrator",
            Portrait = "smuggler",
            Text = "Orin deserved better. So did the forty-seven who came with you, and the thousands who came before. The city doesn't owe you grief or ceremony. It owes you nothing. But the Underneath — the Underneath is yours now too. You learned your way through the dark. That is not nothing. That is everything.",
            AutoNext = "faction_epilogue"
        });

        Add(d, new DialogueNode
        {
            Id = "final_monologue_check_soldier",
            Speaker = "Narrator",
            Portrait = "soldier",
            RequireFlag = "soldier_path",
            FallbackId = "final_monologue_check_constable",
            Text = "Three years since the guns. You thought you were done with tactics. Instead you found a different kind of front — not lines in the dirt but lines in the city, the boundary between who the Burgue decided mattered and who it decided to forget. Crane saw those lines as fortifications to hold. You saw them as trenches to cross.",
            AutoNext = "final_monologue_soldier_2"
        });

        Add(d, new DialogueNode
        {
            Id = "final_monologue_soldier_2",
            Speaker = "Narrator",
            Portrait = "soldier",
            Text = "Torin asked you once what you intended to do. You said: act. You didn't know what you meant then. You know now. You go home. You sleep without dreaming of Tirnanoc for the first time in three years. In the morning you go back to the Row. There is still work.",
            AutoNext = "faction_epilogue"
        });

        Add(d, new DialogueNode
        {
            Id = "final_monologue_check_constable",
            Speaker = "Narrator",
            Portrait = "constable",
            RequireFlag = "constable_path",
            FallbackId = "final_monologue_check_mima",
            Text = "You put the badge back in your pocket. Not because you resigned — because you stopped needing to hold it in your hand to know what it was supposed to mean. The institution didn't fail. The institution was used by people who understood it better than they should have. That distinction matters. It is the only reason you did not walk away.",
            AutoNext = "final_monologue_constable_2"
        });

        Add(d, new DialogueNode
        {
            Id = "final_monologue_constable_2",
            Speaker = "Narrator",
            Portrait = "constable",
            Text = "Krill gets the commendation. The paperwork does not mention the Underneath or the testimonies or any of the reasons why the case actually broke. That is how institutions survive. You sign the report without adding the missing pages, because you already put the missing pages somewhere safe. The record keeper is not always the one who writes the record.",
            AutoNext = "faction_epilogue"
        });

        Add(d, new DialogueNode
        {
            Id = "final_monologue_check_mima",
            Speaker = "Narrator",
            Portrait = "narrator",
            RequireFlag = "mima_path",
            FallbackId = "final_monologue_check_inspector",
            Text = "The dead man's vials are in the evidence room at Precinct 6 now, properly tagged. The family knows. They will not stop using the network — they have nowhere else to go. That is the difficult fact of care: you cannot make people safe by keeping them afraid. All you can do is keep showing up.",
            AutoNext = "final_monologue_mima_2"
        });

        Add(d, new DialogueNode
        {
            Id = "final_monologue_mima_2",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "You go back to the Apothecary. Aofie has made tea. There are three names on the workbench — people who need remedies today. You begin. The city heals badly. It heals anyway. So do you.",
            AutoNext = "faction_epilogue"
        });

        Add(d, new DialogueNode
        {
            Id = "final_monologue_check_inspector",
            Speaker = "Narrator",
            Portrait = "inspector",
            RequireFlag = "inspector_path",
            FallbackId = "final_monologue_mira",
            Text = "The case is closed. That is what the paperwork says. The arrest of Crane's financial network, the exposure of the node-site activity — it goes into a file marked RESOLVED, with three pages of evidence and forty pages of procedure. You know which pages matter. So does Philo.",
            AutoNext = "final_monologue_inspector_2"
        });

        Add(d, new DialogueNode
        {
            Id = "final_monologue_inspector_2",
            Speaker = "Narrator",
            Portrait = "inspector",
            Text = "The Row did not thank you. The Row does not trust Inspectors enough for that — and you have spent the last week understanding exactly why. Trust is earned with a different currency than rank. You paid something toward it today. You will keep paying. The investigation never really ends — it just finds a new thread to pull.",
            AutoNext = "faction_epilogue"
        });

        Add(d, new DialogueNode
        {
            Id = "final_monologue_mira",
            Speaker = "Mira",
            Portrait = "mira",
            Text = "I used to think maps were the most honest things in the world — they showed you exactly what was there. But my father knew better. A map is a choice. A choice about what to name, what to include, what to mark as passage and what to mark as wall. He mapped a city for people the city had chosen to forget. He gave them a way through.",
            AutoNext = "final_monologue_2"
        });

        Add(d, new DialogueNode
        {
            Id = "final_monologue_2",
            Speaker = "Mira",
            Portrait = "mira",
            Text = "The Burgue is still broken. The war is still not over. Crane was right that the reckoning will come — he was wrong about what form it should take. Hope is not a delusion. Sometimes hope is the most radical map you can draw: a line from here to somewhere better, through the dark, one careful step at a time.",
            AutoNext = "faction_epilogue"
        });

        // ── Faction epilogue chain ────────────────────────────
        // Dispatch: constabulary → ravens → community → balanced → credits
        // FactionSystem.UpdateDominantFlags() keeps the relevant GameState flag current.

        Add(d, new DialogueNode
        {
            Id = "faction_epilogue",
            RequireFlag = "faction_constabulary_dominant",
            FallbackId = "faction_epilogue_ravens",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "The Burgue's institutions remember this season as the one when order was restored. The name Crane disappears from the official record — redacted, archived, filed under RESOLVED. In its place: a commendation to Precinct Six. The inquest is closed. The law found its footing.",
            AutoNext = "faction_epilogue_constabulary_2"
        });

        Add(d, new DialogueNode
        {
            Id = "faction_epilogue_constabulary_2",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "Whether that is the same as justice depends on who you ask. On Carnival Row, people are still asking. They will not stop. The law, for once, is listening — or at least pretending to. In The Burgue, pretending is sometimes where it starts.",
            AutoNext = "credits"
        });

        Add(d, new DialogueNode
        {
            Id = "faction_epilogue_ravens",
            RequireFlag = "faction_ravens_dominant",
            FallbackId = "faction_epilogue_community",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "The Black Ravens do not disappear after Crane — they grow quieter and larger, the way a river does when it finally finds its bed. Moonshadow sends you a message three weeks later: one line, no signature. 'The route is clear.' The Burgue's institutions will not notice for six months.",
            AutoNext = "faction_epilogue_ravens_2"
        });

        Add(d, new DialogueNode
        {
            Id = "faction_epilogue_ravens_2",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "By then the network will be part of the city the way the canals are — invisible until you need it, and then completely obvious that it was always there. You made that possible. Not alone. But you were one of the threads.",
            AutoNext = "credits"
        });

        Add(d, new DialogueNode
        {
            Id = "faction_epilogue_community",
            RequireFlag = "faction_community_dominant",
            FallbackId = "faction_epilogue_balanced",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "Carnival Row does not transform overnight. That is not how transformation works in a city like this. What changes is the texture of the days — the number of people who say good morning and mean it, the length of the market hours, the way the lamp-lighter pauses when he reaches the Row now, as though he is reading something there.",
            AutoNext = "faction_epilogue_community_2"
        });

        Add(d, new DialogueNode
        {
            Id = "faction_epilogue_community_2",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "Small things. Enormous things. The difference between them is time, and how much of it you are willing to keep showing up for. You have proven willing. The Row has noticed.",
            AutoNext = "credits"
        });

        Add(d, new DialogueNode
        {
            Id = "faction_epilogue_balanced",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "No single version of The Burgue won. The constables patrol; the Ravens organize; the Row endures. You moved between them like a needle through cloth — not choosing a thread but pulling them, briefly, closer. The tension will return. It always does.",
            AutoNext = "faction_epilogue_balanced_2"
        });

        Add(d, new DialogueNode
        {
            Id = "faction_epilogue_balanced_2",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "The city is still broken. The fractures run differently now. You held the center, which is harder than picking a side and requires the kind of courage that is rarely recognised as such. It is recognised here.",
            AutoNext = "credits"
        });

        Add(d, new DialogueNode
        {
            Id = "credits",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "CARNIVAL ROW: THE CARTOGRAPHER'S DAUGHTER\n\nFor all who find their way through the dark.\n\n─────────────────────────────\n\nPress SPACE to return to the beginning.",
            SetFlags = new[] { "game_complete" }
        });

        // ── New room arrival narrations ────────────────────────

        Add(d, new DialogueNode
        {
            Id = "apothecary_arrive",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "The door is heavy with hanging dried herbs. Bundles of feverfew, moonbloom, and things you have no name for crowd the shelves — fae remedies older than The Burgue itself. A soft green light pools around a brazier in the back where a woman in patched robes tends something that smells of pine and copper. — Find Aofie Tsigani. —",
            SetFlags = new[] { "obj:Speak with Aofie Tsigani" }
        });

        Add(d, new DialogueNode
        {
            Id = "tetterby_arrive",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "The Tetterby Hotel carries its former elegance like an old wound — crimson curtains now faded to the colour of dried blood, chandeliers missing half their candles, a stage where something once played to packed houses. Tonight it plays to stragglers, exiles, and those with nowhere else to be beautiful. — Find Tourmaline near the stage. —",
            SetFlags = new[] { "obj:Find Tourmaline near the stage • speak with Mabel" }
        });

        Add(d, new DialogueNode
        {
            Id = "finistere_arrive",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "Finistere Crossing — where The Burgue's human merchant class promenades under gas-lamp light, pretending the world beyond their marble pillars does not exist. The fountain still runs. The carriages still gleam. The fae are still invisible, except when convenient. — Someone is watching the crossing too carefully. —",
            SetFlags = new[] { "obj:Speak with Philo Philostrate • head to Precinct 6 or Tetterby Hotel" }
        });

        Add(d, new DialogueNode
        {
            Id = "precinct6_arrive",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "Precinct Six smells of stale tobacco, old fear, and the particular despair of paperwork. Iron bars divide the booking area from the offices. Constables move with the weary efficiency of people who have long since stopped asking which side of the bars is freer. — Officer Bottom is at his desk. —",
            SetFlags = new[] { "obj:Speak with Officer Bottom • exit ← to Finistere Crossing" }
        });

        // ── Aofie Tsigani — Haruspex & Apothecary ────────────

        Add(d, new DialogueNode
        {
            Id = "aofie_intro",
            Speaker = "Aofie Tsigani",
            Portrait = "aofie",
            SetFlags = new[] { "aofie_talked" },
            Text = "\"I see it in your hands. You have been holding something that is not yours to carry alone.\" She does not look up from the copper bowl she stirs. \"Most people come to me for physick. Some come for other things. What do you need, traveller?\"",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "I need medicine. Something for wounds.",
                    NextId = "aofie_medicine",
                    RequireNotFlag = "aofie_item_given"
                },
                new DialogueChoice
                {
                    Text = "I need Pix Dust — for speed.",
                    NextId = "aofie_pixdust",
                    RequireFlag = "trusts_verity",
                    RequireNotFlag = "aofie_pixdust_given"
                },
                new DialogueChoice
                {
                    Text = "I need a Haruspex Charm — for persuasion.",
                    NextId = "aofie_charm",
                    RequireFlag = "philo_murders_discussed",
                    RequireNotFlag = "aofie_charm_given"
                },
                new DialogueChoice
                {
                    Text = "I need a Coal Smoke Bomb — for crowd control.",
                    NextId = "aofie_smokebomb",
                    RequireFlag = "at_black_row",
                    RequireNotFlag = "aofie_smokebomb_given"
                },
                new DialogueChoice { Text = "Read the auspices — tell me what you see.",      NextId = "aofie_reading" },
                new DialogueChoice { Text = "I'm looking for information about the murders.", NextId = "aofie_murders" },
                new DialogueChoice { Text = "Just browsing.",                                 NextId = "aofie_browse" },
                new DialogueChoice
                {
                    Text = "That is moonbloom and lichen-wort in the bowl — nightshade compound. You're preparing a sleep draught.",
                    NextId = "aofie_healer_exchange",
                    FailNextId = "aofie_browse",
                    RequireSkill = "Healing",
                    SkillCheckDifficulty = "Trained"
                },
                new DialogueChoice
                {
                    Text = "The pattern on that copper bowl is old Tirnanoc — pre-war ceremonial ware.",
                    NextId = "aofie_lore_exchange",
                    FailNextId = "aofie_browse",
                    RequireSkill = "Lore",
                    SkillCheckDifficulty = "Trained"
                },
            }
        });

        Add(d, new DialogueNode
        {
            Id = "aofie_medicine",
            Speaker = "Aofie Tsigani",
            Portrait = "aofie",
            Text = "\"Then you are fortunate. I have a restorative prepared — moonbloom and iron-root, good for what steel leaves behind. Take it. If you find more trouble than it can mend, come back.\" She presses a small vial into your hands.",
            SetFlags = new[] { "aofie_gave_medicine" }
        });

        Add(d, new DialogueNode
        {
            Id = "aofie_healer_exchange",
            Speaker = "Aofie Tsigani",
            Portrait = "aofie",
            Text = "She looks up for the first time. Really looks. \"You know your plants.\" Not a question. She sets down the bowl. \"The nightshade is not for sleep. It is for pain suppression — post-injury, controlled dosage. I've been making it for the families in the Row who cannot afford Burgue physick.\" She selects three vials without hesitation. \"Take these. You know how to use them.\"",
            SetFlags = new[] { "aofie_gave_medicine", "aofie_healer_known" },
            JournalEntry = "Aofie recognized me as a healer. She's been providing free physick to Row families. The Burgue's formal medicine doesn't reach them — she fills the gap.",
            JournalEntryTitle = "Aofie's Practice"
        });

        Add(d, new DialogueNode
        {
            Id = "aofie_lore_exchange",
            Speaker = "Aofie Tsigani",
            Portrait = "aofie",
            Text = "She goes still. Then she sets down the bowl very carefully. \"Forty years I have had that bowl and no one from The Burgue has ever known what it was.\" She studies your face. \"You know the Tirnanoc ceremonies. Then you understand what it means that they are burning.\" She reaches under the counter. \"I was saving this for someone who would understand what it is. I think that is you.\"",
            SetFlags = new[] { "aofie_charm_given", "aofie_lore_known" },
            JournalEntry = "Aofie gave me the Haruspex Charm because I recognized the Tirnanoc bowl. She said she was 'saving it for someone who would understand what it is.' Whatever it does — it was meant to find the right hands.",
            JournalEntryTitle = "The Charm's Origin"
        });

        Add(d, new DialogueNode
        {
            Id = "aofie_reading",
            Speaker = "Aofie Tsigani",
            Portrait = "aofie",
            Text = "She tilts the bowl and studies the patterns the herbs leave against copper. A long silence. \"The city is a wound,\" she says finally. \"You are not its cause. But you could be — if you choose wrong at the moment that matters. Someone close to you is keeping a secret that will cost you everything. I cannot tell you who. The smoke does not name names.\""
        });

        Add(d, new DialogueNode
        {
            Id = "aofie_murders",
            Speaker = "Aofie Tsigani",
            Portrait = "aofie",
            Text = "Her hands still. \"The killings. Yes.\" She turns to face you properly. \"There is a pattern in them — not random violence but ritual. Old Pact war magic, adapted. Someone is trying to open a door that was closed for very good reason. I have seen what comes through such doors.\" She meets your eyes. \"Be careful who you trust with this knowledge. Some of them already know.\""
        });

        Add(d, new DialogueNode
        {
            Id = "aofie_browse",
            Speaker = "Aofie Tsigani",
            Portrait = "aofie",
            Text = "\"Then browse. But if anything calls to you from the shelves — listen. Things here have their own opinions about who should carry them.\" She turns back to her work. The shop breathes around you, patient and old."
        });

        Add(d, new DialogueNode
        {
            Id = "aofie_pixdust",
            Speaker = "Aofie Tsigani",
            Portrait = "aofie",
            Text = "She draws a small iridescent vial from beneath the counter — Pix Dust, the real kind, not the market forgeries. \"Speed is not just movement,\" she says. \"It is clarity. Reaction. The moment between thought and action. Use it wisely.\"",
            SetFlags = new[] { "aofie_pixdust_given" }
        });

        Add(d, new DialogueNode
        {
            Id = "aofie_charm",
            Speaker = "Aofie Tsigani",
            Portrait = "aofie",
            Text = "She places a medallion on the counter — an eye in a sunburst, old Haruspex design. \"Words are one kind of truth. This helps the other kind reach people.\" A pause. \"It does not make you more persuasive. It makes you easier to trust. There is a difference.\"",
            SetFlags = new[] { "aofie_charm_given" }
        });

        Add(d, new DialogueNode
        {
            Id = "aofie_smokebomb",
            Speaker = "Aofie Tsigani",
            Portrait = "aofie",
            Text = "She lifts a dark iron sphere from the shelf behind her, wrapped in a square of oilcloth. \"Coal-packed smoke charge. Old constabulary surplus — they stopped using them when they decided they preferred their quarry to see what was coming.\" She sets it on the counter. \"For you, it might be the opposite.\"",
            SetFlags = new[] { "aofie_smokebomb_given" }
        });

        // ── Tourmaline Larou — Poet & Safe House ─────────────

        // Entry check: chain — testimony_delivered → closure; quest_done → after_quest; safehouse_known → quest; intro
        Add(d, new DialogueNode
        {
            Id = "tourmaline_check",
            RequireFlag = "verity_testimony_received",
            FallbackId = "tourmaline_check_quest",
            Speaker = "Tourmaline Larou",
            Portrait = "tourmaline",
            Text = "She is playing when you come back in. When she sees your expression she stops mid-phrase and closes her eyes. Then: \"Safe.\" Not a question. She breathes out slowly. \"She kept it safe.\" She sits quietly for a moment, then opens the piano lid again. \"Thank you. Now let me play you something that deserves to be played in a city that still has a chance.\"",
            SetFlags = new[] { "tourmaline_loop_closed" },
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "I need to rest.",
                    NextId = "tourmaline_rest_offer",
                    RequireFlag = "tetterby_safehouse_known",
                    RequireNotFlag = "safehouse_rested_session"
                },
                new DialogueChoice { Text = "How are you holding up?",              NextId = "tourmaline_holding_up" },
                new DialogueChoice { Text = "Just listening. The music is good.",   NextId = "tourmaline_music_good" },
            }
        });

        Add(d, new DialogueNode
        {
            Id = "tourmaline_check_quest",
            RequireFlag = "tourmaline_quest_done",
            FallbackId = "tourmaline_check2",
            Speaker = "Tourmaline Larou",
            Portrait = "tourmaline",
            Text = "She is on stage, playing something quiet and slow. She nods when she sees you but doesn't stop playing. The music says what she can't: I am still here. The hotel is still here. Come back when you need to.",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "I need to rest.",
                    NextId = "tourmaline_rest_offer",
                    RequireFlag = "tetterby_safehouse_known",
                    RequireNotFlag = "safehouse_rested_session"
                },
                new DialogueChoice { Text = "How are you holding up?",              NextId = "tourmaline_holding_up" },
                new DialogueChoice { Text = "Just listening. The music is good.",   NextId = "tourmaline_music_good" },
            }
        });

        Add(d, new DialogueNode
        {
            Id = "tourmaline_check2",
            RequireFlag = "tetterby_safehouse_known",
            FallbackId = "tourmaline_intro",
            Speaker = "Tourmaline Larou",
            Portrait = "tourmaline",
            Text = "She's behind the stage when you arrive — not performing, not writing. She looks up when she hears you and something in her expression relaxes. \"Good. I was beginning to think I'd have to find you.\" She glances toward the door. \"Someone was asking about me. Someone who didn't come for the music.\"",
            AutoNext = "tourmaline_quest_start"
        });

        Add(d, new DialogueNode
        {
            Id = "tourmaline_quest_start",
            Speaker = "Tourmaline Larou",
            Portrait = "tourmaline",
            Text = "She holds up her notebook. \"I have been writing poetry about the Row for three years. Everyone knows that. What they don't know is that the last forty pages are witness testimonies — names, dates, what people saw before the bodies were found. Coded, but not invisibly.\" She turns the book in her hands. \"Someone from Crane's people came to the door yesterday and asked if I kept records of guests. They were not asking about guests.\"",
            AutoNext = "tourmaline_quest_choice",
            JournalEntry = "Tourmaline's notebook contains coded witness testimonies about the Row murders. Crane's people came looking. She needs the evidence preserved somewhere safe before they come back.",
            JournalEntryTitle = "The Notebook"
        });

        Add(d, new DialogueNode
        {
            Id = "tourmaline_quest_choice",
            Speaker = "Tourmaline Larou",
            Portrait = "tourmaline",
            Text = "\"I have two options and I don't like either.\" She sets the notebook on the piano. \"I can send it to a journalist at the Rag — outside The Burgue's jurisdiction, might actually print it, might also get them killed. Or I can put it in the Underneath — let Verity's people hold it, safe but silent.\" A beat. \"I think you know which path leads where. I think you also know which one I'm afraid of.\"",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "Send it to the journalist. Crane can't suppress what's already printed.",
                    NextId = "tourmaline_send_rag",
                    SetFlags = new[] { "tourmaline_testimony_sent", "tourmaline_quest_done" },
                    JournalEntry = "Agreed to help Tourmaline get the testimonies to The Colonial Rag. If it prints, Crane loses the ability to bury this quietly.",
                    JournalEntryTitle = "The Publication Path"
                },
                new DialogueChoice
                {
                    Text = "Put it in the Underneath — let Verity archive it safely.",
                    NextId = "tourmaline_send_underneath",
                    SetFlags = new[] { "tourmaline_testimony_hidden", "tourmaline_quest_done" },
                    JournalEntry = "Agreed to help Tourmaline move the testimonies to the Underneath archive. Safe — but only useful if someone knows to look.",
                    JournalEntryTitle = "The Archive Path"
                },
                new DialogueChoice
                {
                    Text = "Destroy it. The lives of the witnesses matter more than the record.",
                    NextId = "tourmaline_burn_it",
                    SetFlags = new[] { "tourmaline_testimony_burned", "tourmaline_quest_done" },
                    JournalEntry = "Told Tourmaline to burn the testimonies. The witnesses are alive. That has to be worth more than evidence.",
                    JournalEntryTitle = "The Fire"
                }
            }
        });

        Add(d, new DialogueNode
        {
            Id = "tourmaline_send_rag",
            Speaker = "Tourmaline Larou",
            Portrait = "tourmaline",
            RequireFlag = "tourmaline_testimony_sent",
            Text = "She tears out the last forty pages and rolls them tight. \"The Colonial Rag's correspondent is called Brannagh — she drinks at the Lamplighter near Parliament Wharf.\" She presses the roll into your hands. \"Tell her it's from the Pix poet who plays piano for birds. She'll know what to do.\"",
            SetFlags = new[] { "obj:Deliver Tourmaline's testimonies to Brannagh at the Lamplighter" }
        });

        Add(d, new DialogueNode
        {
            Id = "tourmaline_send_underneath",
            Speaker = "Tourmaline Larou",
            Portrait = "tourmaline",
            RequireFlag = "tourmaline_testimony_hidden",
            Text = "She closes the notebook and wraps it in oilcloth from under the piano. \"Give this to Verity. She'll understand what it is. Tell her it's a second copy of the map — she'll know what that means even if she doesn't know what she's holding.\"",
            SetFlags = new[] { "obj:Deliver Tourmaline's notebook to Verity in the Underneath" }
        });

        Add(d, new DialogueNode
        {
            Id = "tourmaline_burn_it",
            Speaker = "Tourmaline Larou",
            Portrait = "tourmaline",
            RequireFlag = "tourmaline_testimony_burned",
            Text = "She looks at the notebook for a long time. Then she walks to the candle on the piano and holds the spine to the flame. It takes a moment. She watches it burn with the particular expression of someone who has made peace with a sacrifice they didn't want to make. \"The witnesses remember,\" she says quietly. \"Memory doesn't burn.\""
        });

        Add(d, new DialogueNode
        {
            Id = "tourmaline_holding_up",
            Speaker = "Tourmaline Larou",
            Portrait = "tourmaline",
            Text = "\"The man came back. Once. He stood at the bar for half an hour and left.\" A half-beat. \"I played louder.\" She lets the last chord fade. \"I am holding up because the alternative is lying down, and I have never been very good at that.\""
        });

        Add(d, new DialogueNode
        {
            Id = "tourmaline_music_good",
            Speaker = "Tourmaline Larou",
            Portrait = "tourmaline",
            Text = "She finishes the phrase and looks up. \"It's an Anoun composition — pre-Pact, from before any of this started. I learned it from a woman who remembered it from a woman who remembered it.\" She plays the opening bars again, slower. \"That's what memory does. It keeps going.\""
        });

        // Main Tourmaline intro (fallback for first-time visitors)
        Add(d, new DialogueNode
        {
            Id = "tourmaline_intro",
            Speaker = "Tourmaline Larou",
            Portrait = "tourmaline",
            SetFlags = new[] { "tourmaline_talked" },
            Text = "She is sitting on the edge of the stage, feet dangling, scribbling in a notebook. Pix iridescence catches what little light there is. She looks up without surprise. \"You have that look,\" she says, \"of someone who needs somewhere to be that isn't anywhere official.\"",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "I need somewhere safe to meet people.",
                    NextId = "tourmaline_safehouse",
                    RequireNotFlag = "tetterby_safehouse_known"
                },
                new DialogueChoice
                {
                    Text = "I need to rest — is the back room free?",
                    NextId = "tourmaline_rest_offer",
                    RequireFlag = "tetterby_safehouse_known",
                    RequireNotFlag = "safehouse_rested_session"
                },
                new DialogueChoice
                {
                    Text = "I need to rest.",
                    NextId = "tourmaline_rest_busy",
                    RequireFlag = "safehouse_rested_session"
                },
                new DialogueChoice { Text = "I heard you know things. About the Row.", NextId = "tourmaline_intel" },
                new DialogueChoice { Text = "What are you writing?",                   NextId = "tourmaline_poetry" },
            }
        });

        Add(d, new DialogueNode
        {
            Id = "tourmaline_safehouse",
            Speaker = "Tourmaline Larou",
            Portrait = "tourmaline",
            Text = "\"The Tetterby has a back room that doesn't appear on the constabulary's map. I maintain that oversight deliberately.\" She pauses. \"It is available to you. Come back when you need to recover — it is quieter in the evening.\"",
            SetFlags = new[] { "tetterby_safehouse_known" }
        });

        Add(d, new DialogueNode
        {
            Id = "tourmaline_rest_offer",
            Speaker = "Tourmaline Larou",
            Portrait = "tourmaline",
            Text = "\"It's free.\" She closes her notebook and stands. \"Come.\" She leads you through a door behind the stage, down a short hallway, into a small room with a cot, a basin, and a candle. The noise of the hotel fades. \"Take what time you need.\"",
            AutoNext = "tourmaline_rest_taken"
        });

        Add(d, new DialogueNode
        {
            Id = "tourmaline_rest_taken",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "The back room is still. You sleep — not well, but enough. When you wake, the candle has burned low and your body remembers what rest feels like. You feel capable again.",
            SetFlags = new[] { "safehouse_needs_rest", "safehouse_rested_session" }
        });

        Add(d, new DialogueNode
        {
            Id = "tourmaline_rest_busy",
            Speaker = "Tourmaline Larou",
            Portrait = "tourmaline",
            Text = "She glances toward the back. \"You've already used it today. Come back tomorrow — or when your situation changes.\" A small pause. \"You look better than you did, at least.\""
        });

        Add(d, new DialogueNode
        {
            Id = "tourmaline_intel",
            Speaker = "Tourmaline Larou",
            Portrait = "tourmaline",
            Text = "\"The Row is three things at once: a market, a prison, and a pressure cooker. What people say to poets they won't say to journalists or constables.\" She closes her notebook. \"I know where the tension is highest. I know which pubs are fronts. And I know Officer Bottom takes bribes on alternating Tuesdays. That last one is free. Use it wisely.\""
        });

        Add(d, new DialogueNode
        {
            Id = "tourmaline_poetry",
            Speaker = "Tourmaline Larou",
            Portrait = "tourmaline",
            Text = "She holds up the notebook. The page is covered in what looks like weather patterns, not words. \"Elegy for a city that doesn't know it's dying,\" she says. \"I've been working on it since the war ended. I keep hoping I'll be wrong enough to stop.\" A beat. \"Are you staying for the set? The band is terrible but honest. That counts for something.\""
        });

        // ── Mabel Sulleypond — Faun Spy ──────────────────────

        Add(d, new DialogueNode
        {
            Id = "mabel_intro",
            Speaker = "Mabel Sulleypond",
            Portrait = "mabel",
            SetFlags = new[] { "mabel_talked" },
            Text = "She is nursing a drink and watching the room with the calm attention of someone cataloguing exits. She glances at you. \"Sit down before someone notices you hovering. In this city, the thing that looks most innocent is the one counting the doors.\"",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice { Text = "What do you know about the Black Ravens?",            NextId = "mabel_ravens" },
                new DialogueChoice { Text = "I need help finding someone in the fae community.",   NextId = "mabel_network" },
                new DialogueChoice { Text = "Who are you, exactly?",                               NextId = "mabel_identity" },
            }
        });

        Add(d, new DialogueNode
        {
            Id = "mabel_ravens",
            Speaker = "Mabel Sulleypond",
            Portrait = "mabel",
            Text = "\"Moonshadow runs them. Smarter than she looks, which is saying something because she looks very smart indeed.\" Mabel sips her drink. \"The Ravens protect fae who fall through the constabulary's gaps — which is most fae, most of the time. Whether that makes them heroic or simply necessary depends entirely on where you sit at dinner.\""
        });

        Add(d, new DialogueNode
        {
            Id = "mabel_network",
            Speaker = "Mabel Sulleypond",
            Portrait = "mabel",
            Text = "\"Tell me the name and I'll tell you if they're findable.\" She waits. The calculation behind her eyes is precise and unhurried. \"My network reaches into places the constabulary doesn't look. Which is most places, if we are being honest about the constabulary.\""
        });

        Add(d, new DialogueNode
        {
            Id = "mabel_identity",
            Speaker = "Mabel Sulleypond",
            Portrait = "mabel",
            Text = "\"I am a nanny, officially. I look after children.\" A small smile. \"And I keep track of who in this city is using those children as leverage, which side they're playing, and what they're afraid of. Information is the only currency that holds its value when everything else collapses.\" She tilts her head. \"Now. Why are you asking?\""
        });

        // ── Philo Philostrate — Inspector ─────────────────────

        Add(d, new DialogueNode
        {
            Id = "philo_intro",
            Speaker = "Philo Philostrate",
            Portrait = "philo",
            SetFlags = new[] { "philo_talked" },
            Text = "He is standing at the fountain's edge, staring at the water as if it owes him something. He does not look like a constable — too tired, too careful. When he notices you, he makes the assessment quickly and files it. \"You're not from the Crossing. What brings you up here?\"",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice { Text = "I am investigating the killings. So are you, I think.",    NextId = "philo_murders" },
                new DialogueChoice { Text = "I heard you are someone who can be trusted.",              NextId = "philo_trust" },
                new DialogueChoice { Text = "Just passing through.",                                    NextId = "philo_passing" },
                new DialogueChoice
                {
                    Text = "That dossier under your coat — you're not supposed to have that.",
                    NextId = "philo_detected",
                    FailNextId = "philo_trust",
                    RequireSkill = "Detection",
                    SkillCheckDifficulty = "Trained"
                },
            }
        });

        Add(d, new DialogueNode
        {
            Id = "philo_detected",
            Speaker = "Philo Philostrate",
            Portrait = "philo",
            Text = "His hand moves to his coat front before he can stop it. Then he breathes out, slowly. \"So. You have eyes.\" He glances left and right, satisfied no one is watching. \"The dossier is on a man named Orach — who the official record calls Crane. He's not Pact. He's ours. Burgue-trained, Burgue-funded, doing to the Row what we did abroad.\" He holds the dossier out. \"You should have this more than I should.\"",
            JournalEntry = "Philo was carrying Orach/Crane's dossier. Crane is not Pact — he's domestic intelligence, Burgue-funded. He's running a domestic suppression operation against the Underneath network.",
            JournalEntryTitle = "The Dossier",
            SetFlags = new[] { "philo_murders_discussed", "philo_knows_crane", "knows_crane_name",
                               "obj:Find the Underneath — Crane is moving on the network. Go through Black Row." }
        });

        Add(d, new DialogueNode
        {
            Id = "philo_murders",
            Speaker = "Philo Philostrate",
            Portrait = "philo",
            Text = "He turns from the fountain. Something behind his expression shifts. \"Who told you I was working the killings?\" A pause. \"Don't answer. You found me by looking — that means you're either clever or desperate. Both groups are occasionally useful.\" He reaches into his coat. \"There's a pattern to the bodies. Someone is trying hard to make it look like fae ritual. I think they're wrong about what fae ritual looks like.\"",
            JournalEntry = "Philo Philostrate is investigating the Row killings independently. He believes the fae ritual staging is fabricated — the real killer understands fae culture well enough to fake it, which means they're educated. Possibly Pact-trained.",
            JournalEntryTitle = "Philo's Theory",
            SetFlags = new[] { "philo_murders_discussed" }
        });

        // If Inspector already has Bottom's intel about Orach/Crane, Philo can connect the dots
        Add(d, new DialogueNode
        {
            Id = "philo_check",
            RequireFlag = "knows_crane_name",
            FallbackId = "philo_intro",
            Speaker = "Philo Philostrate",
            Portrait = "philo",
            Text = "He takes one look at you and straightens from the fountain. \"Inspector. I've been expecting someone to come to me eventually. What you know about the file closures — is Orach one of the names you found?\"",
            AutoNext = "philo_orach_connection"
        });

        Add(d, new DialogueNode
        {
            Id = "philo_orach_connection",
            Speaker = "Philo Philostrate",
            Portrait = "philo",
            RequireFlag = "knows_crane_name",
            Text = "\"Orach trained in Republic intelligence during the war. He has a gift for making problems disappear — investigations, witnesses, entire files. The three fae deaths on the Row? They follow a pattern I've seen before: pre-operational scouting. Someone is mapping ground for something larger.\" He pauses. \"There's a network under the city. He wants it. If he gets it, the bodies won't be three.\"",
            JournalEntry = "Philo confirms Orach/Crane is Republic-trained, specialising in suppression. The killings are pre-operational scouting for access to the Underneath — a fae network Crane wants to control or destroy. Philo is heading for the Underneath junction tonight.",
            JournalEntryTitle = "Philo and Orach",
            SetFlags = new[] { "philo_knows_crane", "philo_murders_discussed",
                               "obj:Find the Underneath — Crane is moving on the network tonight" }
        });

        Add(d, new DialogueNode
        {
            Id = "philo_trust",
            Speaker = "Philo Philostrate",
            Portrait = "philo",
            Text = "Something complicated crosses his face. \"People trust me for different reasons, and I have let most of those reasons down at least once.\" He looks back at the fountain. \"What I can offer is honesty about what I know and what I don't. That's rarer than you'd think in uniform. Ask your question.\""
        });

        Add(d, new DialogueNode
        {
            Id = "philo_passing",
            Speaker = "Philo Philostrate",
            Portrait = "philo",
            Text = "He studies you a moment. \"Then keep passing. And if anything you happen to see while passing seems worth reporting — you didn't see me here, and I wasn't listening.\" He turns back to the fountain. The unspoken offer hangs in the air."
        });

        // ── Officer Bottom — Corrupt Constable ────────────────

        Add(d, new DialogueNode
        {
            Id = "bottom_intro",
            Speaker = "Officer Bottom",
            Portrait = "bottom",
            SetFlags = new[] { "bottom_talked" },
            Text = "He is the kind of man who has made an art of looking busy while doing nothing. He clocks you from across the booking desk and produces a practiced expression of bureaucratic welcome. \"Official business? Come to the desk. Unofficial?\" He drops his voice. \"That costs more.\"",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice { Text = "Official. I need access to arrest records.",             NextId = "bottom_official" },
                new DialogueChoice { Text = "Unofficial. I need a prisoner released.",               NextId = "bottom_unofficial" },
                new DialogueChoice { Text = "I am here about the murders on the Row.",               NextId = "bottom_murders" },
                new DialogueChoice { Text = "I know you take bribes on Tuesdays. Today is Tuesday.", NextId = "bottom_bribe" },
                new DialogueChoice
                {
                    Text = "I know the law well enough to make your life very complicated.",
                    NextId = "bottom_law_passed",
                    FailNextId = "bottom_law_failed",
                    RequireSkill = "Law",
                    SkillCheckDifficulty = "Trained"
                },
            }
        });

        Add(d, new DialogueNode
        {
            Id = "bottom_official",
            Speaker = "Officer Bottom",
            Portrait = "bottom",
            Text = "\"Records.\" He finds the word deeply unpleasant. \"Subject to the Records Act, section nine, subsection four. Authorisation required. Three to five working days.\" He produces a form from somewhere and slides it across. The form has forty-seven fields. Some of them appear to be in Latin."
        });

        Add(d, new DialogueNode
        {
            Id = "bottom_unofficial",
            Speaker = "Officer Bottom",
            Portrait = "bottom",
            Text = "He names a price that is either a bribe or the lunch menu at the most expensive establishment in Finistere — it is not immediately clear which. \"Paid in advance. I don't do refunds. And if anyone asks, we never spoke, which should be easy because we're not speaking now.\""
        });

        Add(d, new DialogueNode
        {
            Id = "bottom_murders",
            Speaker = "Officer Bottom",
            Portrait = "bottom",
            Text = "His expression shifts. For the first time, something real moves across it — not fear, but the careful rehearsed absence of fear. \"Murders on the Row. Investigated. Closed. Fae-on-fae, territorial. Nothing for Precinct Six to pursue.\" A beat. \"That is the official position. Which I hold. Officially.\""
        });

        Add(d, new DialogueNode
        {
            Id = "bottom_bribe",
            Speaker = "Officer Bottom",
            Portrait = "bottom",
            Text = "He looks at you for a long time. Then he slides a key across the desk. \"Evidence room is downstairs. You have ten minutes. You were never here. I was in the privy. Nobody's business what I do in the privy.\" He picks up a newspaper with exaggerated unconcern.",
            SetFlags = new[] { "bottom_bribed" }
        });

        Add(d, new DialogueNode
        {
            Id = "bottom_law_passed",
            Speaker = "Officer Bottom",
            Portrait = "bottom",
            Text = "He goes very still. You name the specific subsections — the ones about suppressed witness statements, mandatory reporting obligations, the penalties for dereliction that attach to the ranking officer. His expression does not change, but something behind it does. He opens a drawer and removes a dossier without being asked.",
            SetFlags = new[] { "bottom_bribed", "bottom_gave_intel" },
            JournalEntry = "Cited the right statutes. Bottom handed over Orach's dossier without the bribe payment. He knows I could bury him with the paperwork.",
            JournalEntryTitle = "Bottom's Dossier (Legal)"
        });

        Add(d, new DialogueNode
        {
            Id = "bottom_law_failed",
            Speaker = "Officer Bottom",
            Portrait = "bottom",
            Text = "He listens to your statutory argument with an expression of professional appreciation. Then he reaches under the counter and produces a pamphlet. \"Law Society offices are at Parliament Crossing, number nine. They do walk-ins on Wednesdays.\" He returns to his newspaper. \"Good afternoon.\""
        });

        // ── Moonshadow Foxglove — Black Ravens ───────────────

        Add(d, new DialogueNode
        {
            Id = "moonshadow_intro",
            Speaker = "Moonshadow Foxglove",
            Portrait = "moonshadow",
            SetFlags = new[] { "foxglove_talked" },
            Text = "She is leaning against the far wall in the way that only people who have made a study of walls can manage — every exit visible, every approach covered. Her wings are folded tight. When you approach, she does not move. \"I know why you're here,\" she says. \"I know most things that happen in Precinct Six before they happen. The question is whether you are here to cause problems or solve them.\"",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice { Text = "Solve them. I want to work with the Ravens.",         NextId = "moonshadow_alliance" },
                new DialogueChoice { Text = "I have information you need about the killings.",    NextId = "moonshadow_intel" },
                new DialogueChoice { Text = "I am looking for someone the constabulary arrested.", NextId = "moonshadow_prisoner" },
                new DialogueChoice
                {
                    Text = "I fought on the eastern Tirnanoc front. I know what your people lost there.",
                    NextId = "moonshadow_veteran_bond",
                    FailNextId = "moonshadow_alliance",
                    RequireSkill = "Combat",
                    SkillCheckDifficulty = "Trained"
                },
                new DialogueChoice
                {
                    Text = "I've already cleared the dock ravens. They came at me first.",
                    NextId = "moonshadow_dock_cleared",
                    RequireFlag = "dock_ravens_defeated",
                    RequireNotFlag = "moonshadow_contacted"
                },
            }
        });

        Add(d, new DialogueNode
        {
            Id = "moonshadow_veteran_bond",
            Speaker = "Moonshadow Foxglove",
            Portrait = "moonshadow",
            Text = "Something in her posture shifts. Not softening — just recalibrating. \"Third Pact Campaign, eastern front. I lost four of my unit there.\" A beat that could mean anything. \"You fought us.\" Not a question. \"And now you're here asking to work beside us.\" She considers you with the particular attention of someone deciding whether a paradox is interesting or just annoying. \"Tell me what you saw on that front and I'll decide if you're worth the effort.\"",
            AutoNext = "moonshadow_veteran_bond_2",
            SetFlags = new[] { "moonshadow_contacted" }
        });

        Add(d, new DialogueNode
        {
            Id = "moonshadow_veteran_bond_2",
            Speaker = "Narrator",
            Portrait = "soldier",
            Text = "You tell her. Not the official account — the real one. What the orders actually were. What you refused. What you couldn't refuse. By the end she is very still in a way that is different from her usual stillness. \"So you were there for the retreat from Anoun.\" A very long pause. \"My unit was part of that retreat. You are the reason three of my people got out.\"",
            SetFlags = new[] { "moonshadow_war_bond",
                               "obj:Prove worth to the Ravens — Moonshadow is watching" }
        });

        Add(d, new DialogueNode
        {
            Id = "moonshadow_dock_cleared",
            Speaker = "Moonshadow Foxglove",
            Portrait = "moonshadow",
            RequireFlag = "dock_ravens_defeated",
            Text = "She goes very still. \"The dock team.\" Not anger — something more controlled than anger. \"They were unauthorized. Running their own operation on the side. I told Crane's contact three times: the docks are not our territory.\" She meets your eyes. \"You solved a problem I could not solve without it becoming a civil war in our own ranks. That is worth something.\"",
            SetFlags = new[] { "moonshadow_contacted",
                               "obj:Prove worth to the Ravens — Moonshadow is watching" }
        });

        Add(d, new DialogueNode
        {
            Id = "moonshadow_alliance",
            Speaker = "Moonshadow Foxglove",
            Portrait = "moonshadow",
            Text = "\"Working with the Ravens means accepting that our first loyalty is to our people. Not to the law. Not to the Burgue. Not to anyone's idea of how things should go.\" She watches you. \"If you can live with that — come back when you've done something that proves it. Words are cheap in this city. Deeds less so.\"",
            SetFlags = new[] { "moonshadow_contacted" }
        });

        Add(d, new DialogueNode
        {
            Id = "moonshadow_intel",
            Speaker = "Moonshadow Foxglove",
            Portrait = "moonshadow",
            Text = "She is very still. \"Tell me.\" It is not a request. You sense that whatever you say will be evaluated with a precision that would embarrass most inspectors. She has survived in a city that does not want her to survive by being exactly this careful."
        });

        Add(d, new DialogueNode
        {
            Id = "moonshadow_prisoner",
            Speaker = "Moonshadow Foxglove",
            Portrait = "moonshadow",
            Text = "\"Name.\" She waits. \"I track every fae that moves through this precinct. If they are here, I know it. If they are not here anymore —\" A pause. \"Then there are other questions. Who brought them in. What for. Where the paperwork went. Some of those questions have answers I would rather have found before the constabulary did.\""
        });

        // ── Character-specific opening sequences ──────────────
        // Triggered by CharacterCreate selection; these replace or supplement apt_narration
        // The apt_narration node becomes the SHARED entry; the archetype-path sets a flag
        // and the Inspector / Smuggler / Fae paths begin from alternate entry narrations.

        // ── Inspector Opening ──────────────────────────────────
        Add(d, new DialogueNode
        {
            Id = "inspector_opening",
            Speaker = "Narrator",
            Portrait = "inspector",
            Text = "Precinct Six. Three years since the armistice. You have been a constable's inspector for two of them — and in two years you have learned that the law is a tool, like any other, and tools reflect the hands that hold them. Tonight, a new case file lands on your desk. Three fae dead. No suspects. No leads. Just a pattern that someone very clever tried to obscure.",
            AutoNext = "inspector_opening_2",
            SetFlags = new[] { "game_started", "inspector_path", "act1_complete", "visited_Apartment" }
        });

        Add(d, new DialogueNode
        {
            Id = "inspector_opening_2",
            Speaker = "Narrator",
            Portrait = "inspector",
            Text = "You are an Inspector in The Burgue Constabulary. Your methods are your own. Your loyalties are still being decided. The Carnival Row file says: fae-on-fae, territorial, closed. You know that is a lie. Someone made sure it was closed quickly.",
            AutoNext = "inspector_case_file",
            SetFlags = new[] { "at_precinct6", "visited_Precinct6" }
        });

        Add(d, new DialogueNode
        {
            Id = "inspector_case_file",
            Speaker = "Narrator",
            Portrait = "inspector",
            Text = "The file is thin. Three fae dead in the Row over six weeks — Pix, Kobold, Trow. Each case marked 'territorial dispute, likely gang-related.' Closed within forty-eight hours. Someone worked fast. Someone who didn't want these examined.",
            AutoNext = "inspector_witness_note"
        });

        Add(d, new DialogueNode
        {
            Id = "inspector_witness_note",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "Third file: a witness statement crossed through in red ink. Precise, deliberate. You can still read the name beneath: 'Mabel Sulleypond, Faun, Tetterby Hotel.' A nanny. Someone decided she wasn't worth pursuing. Someone was wrong.",
            AutoNext = "inspector_path_choice",
            JournalEntry = "Three deaths closed in 48 hours each. A crossed-out witness: Mabel Sulleypond, Tetterby Hotel. Someone in the Constabulary is suppressing this.",
            JournalEntryTitle = "What the File Hides",
            SetFlags = new[] { "inspector_case_read", "obj:Find Mabel Sulleypond at the Tetterby Hotel • or confront Officer Bottom" }
        });

        Add(d, new DialogueNode
        {
            Id = "inspector_path_choice",
            Speaker = "Inspector",
            Portrait = "inspector",
            Text = "Six weeks. Three deaths. Forty-eight hours to close each. Someone in this building is either complicit or afraid. You are going to find out which.",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "Confront Bottom about the suppressed statement — right now.",
                    NextId = "inspector_confronts_bottom",
                    SetFlags = new[] { "inspector_confronted_bottom" }
                },
                new DialogueChoice
                {
                    Text = "Leave quietly. Reach Mabel before Bottom knows what you've read.",
                    NextId = "inspector_leaves_quiet",
                    SetFlags = new[] { "inspector_quiet_exit" }
                }
            }
        });

        Add(d, new DialogueNode
        {
            Id = "inspector_confronts_bottom",
            Speaker = "Officer Bottom",
            Portrait = "bottom",
            RequireFlag = "inspector_confronted_bottom",
            Text = "You put the Mabel Sulleypond page on his blotter. Face-up. He looks at it. Looks at you. Something behind his eyes does a calculation. \"I was told that statement was unreliable.\" \"Who told you?\" He blinks. \"The duty Sergeant at the time.\" The duty Sergeant retired eight months ago.",
            AutoNext = "inspector_bottom_reveals",
            SetFlags = new[] { "bottom_talked", "bottom_pressured" }
        });

        Add(d, new DialogueNode
        {
            Id = "inspector_bottom_reveals",
            Speaker = "Officer Bottom",
            Portrait = "bottom",
            RequireFlag = "inspector_confronted_bottom",
            Text = "\"On record: I objected.\" He lowers his voice. \"A man named Orach came through. Republic-trained, spoke to the Sergeant privately for forty minutes. Two days later the files were closed. The Sergeant retired on a pension that doesn't quite add up.\" He meets your eyes. \"That is all I know. I would like to continue living.\"",
            JournalEntry = "Orach visited Precinct 6. Met privately with the Sergeant. Files closed 48 hours later. Sergeant retired on an unexplained pension. Orach is the name I'm looking for.",
            JournalEntryTitle = "Bottom's Confession",
            SetFlags = new[] { "knows_crane_name", "bottom_gave_intel",
                               "obj:Find Mabel Sulleypond at Tetterby Hotel — she was a witness before the files were closed" }
        });

        Add(d, new DialogueNode
        {
            Id = "inspector_leaves_quiet",
            Speaker = "Narrator",
            Portrait = "narrator",
            RequireFlag = "inspector_quiet_exit",
            Text = "You straighten the file. Walk out without hurrying. If Bottom knows the suppressed statement has been seen, he has time to warn someone. Better to reach Mabel first — let her tell you what she witnessed before anyone tells her not to.",
            JournalEntry = "Left Precinct 6 without confronting Bottom. Going to Tetterby Hotel first — Mabel Sulleypond saw something. She must speak before anyone silences her.",
            JournalEntryTitle = "Discretion",
            SetFlags = new[] { "obj:Find Mabel Sulleypond at Tetterby Hotel — reach her before anyone warns her off" }
        });

        // ── Smuggler Opening ───────────────────────────────────
        Add(d, new DialogueNode
        {
            Id = "smuggler_opening",
            Speaker = "Narrator",
            Portrait = "smuggler",
            Text = "The docks before dawn. The last refugees from the Tirnanoc passage should have been here an hour ago. They aren't. You have run this route seventeen times without incident. Tonight feels different. The water smells wrong and one of the Black Ravens who was supposed to meet you is dead in an alley off Chandler's Wharf.",
            AutoNext = "smuggler_opening_2",
            SetFlags = new[] { "game_started", "smuggler_path", "act1_complete", "visited_Apartment" }
        });

        Add(d, new DialogueNode
        {
            Id = "smuggler_opening_2",
            Speaker = "Narrator",
            Portrait = "smuggler",
            Text = "You run the Row's underground passages. You move people who the Burgue wants to forget. The pay is terrible and the risks are exceptional. You do it anyway. Tonight, someone wants you to stop.",
            AutoNext = "smuggler_body_scene",
            SetFlags = new[] { "at_docklands", "visited_Docklands" }
        });

        Add(d, new DialogueNode
        {
            Id = "smuggler_body_scene",
            Speaker = "Narrator",
            Portrait = "smuggler",
            Text = "The Raven's body is in an alley off Chandler's Wharf. She's been there two hours — you can tell by the cold. She wasn't ambushed here; there's no sign of a struggle. She was moved. Arranged. Someone wanted her found in this particular alley, at this particular hour, by someone who would come looking.",
            AutoNext = "smuggler_footprints",
            JournalEntry = "Senna is dead. Moved post-mortem to Chandler's Wharf alley. Deliberate placement. Someone knew I'd be the one to find her.",
            JournalEntryTitle = "Senna"
        });

        Add(d, new DialogueNode
        {
            Id = "smuggler_footprints",
            Speaker = "Narrator",
            Portrait = "smuggler",
            Text = "Near the body: a scrap of oilcloth with a mark you recognize — a Kobold way-marker, meaning 'here, below.' A tunnel entrance nearby, barely visible under a rusted grate. The mark is fresh. Someone went down after Senna died. Maybe the refugees went down themselves when the handoff went wrong.",
            AutoNext = "smuggler_crisis_choice",
            JournalEntry = "Kobold way-marker near the body. Fresh. Tunnel entrance under a grate. The refugees may have gone to ground on their own — or been pushed.",
            JournalEntryTitle = "The Way-Marker"
        });

        Add(d, new DialogueNode
        {
            Id = "smuggler_crisis_choice",
            Speaker = "Narrator",
            Portrait = "smuggler",
            Text = "Down through the grate: a dozen people in the dark, pressed together, not speaking. Adults, children, two elders who cannot stand fully upright in the low tunnel. They look at you the way people look at anyone who finds them in the dark — with hope and terror in equal measure.",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "Tell them the truth: Senna is dead and you need to move them now.",
                    NextId = "smuggler_truth_told",
                    SetFlags = new[] { "smuggler_refugees_warned" },
                    JournalEntry = "Told the refugees what happened to Senna. They took it quietly. They've had practice receiving terrible news. We move at midnight.",
                    JournalEntryTitle = "The Hard Truth"
                },
                new DialogueChoice
                {
                    Text = "Don't tell them about Senna yet. Get them moving first.",
                    NextId = "smuggler_truth_delayed",
                    SetFlags = new[] { "smuggler_truth_delayed" },
                    JournalEntry = "Didn't tell them about Senna. Told them there was a route change. They trusted me. I'll have to live with that.",
                    JournalEntryTitle = "A Necessary Lie"
                }
            }
        });

        Add(d, new DialogueNode
        {
            Id = "smuggler_truth_told",
            Speaker = "Refugee Elder",
            Portrait = "narrator",
            RequireFlag = "smuggler_refugees_warned",
            Text = "The eldest among them — a Pix woman with clipped wings, one of the Anoun survivors — speaks for the group. \"We know what it costs to help us.\" She says it without sentiment. \"We have always known. Lead us. We will keep up.\"",
            AutoNext = "smuggler_elder_name",
            SetFlags = new[] { "obj:Lead the refugees through the docks to safety" }
        });

        Add(d, new DialogueNode
        {
            Id = "smuggler_truth_delayed",
            Speaker = "Narrator",
            Portrait = "narrator",
            RequireFlag = "smuggler_truth_delayed",
            Text = "They follow without question. The Pix elder watches your face for the whole of the walk and says nothing. She knows. She has known since you climbed down. She's giving you the space to tell them yourself, eventually. She is more generous than you deserve.",
            AutoNext = "smuggler_elder_name",
            SetFlags = new[] { "obj:Lead the refugees through the docks to safety" }
        });

        Add(d, new DialogueNode
        {
            Id = "smuggler_elder_name",
            Speaker = "Refugee Elder",
            Portrait = "narrator",
            Text = "As you reach the safehouse entrance the elder pauses, turns. \"My name is Sireen. I will not forget yours.\" She presses something small and cold into your palm — a brass disc, stamped with a sun and eight rays. \"Senna carried this. She would want you to have it. She trusted you, even before she knew you.\"\n\nYou look down at the disc. You have seen this symbol before. In the constabulary reports. At the murder scenes.",
            AutoNext = "smuggler_pact_recognition",
            JournalEntry = "Sireen gave me a disc Senna was carrying — a sun-and-rays symbol. I've seen that symbol in the constabulary reports. The same mark found at the murder scenes. Senna knew something. Someone killed her for it.",
            JournalEntryTitle = "The Disc",
            SetFlags = new[] { "smuggler_intel_given", "pact_symbol_seen" }
        });

        Add(d, new DialogueNode
        {
            Id = "smuggler_pact_recognition",
            Speaker = "Narrator",
            Portrait = "smuggler",
            Text = "The symbol is a Haruspex mark — a religious sect from the eastern Pact territories, technically disbanded after the armistice. Technically. The murders, Senna's death, the Kobold way-marker — someone is running an operation in The Burgue under the cover of a dead religion. You need to find out who is financing it.",
            SetFlags = new[] { "obj:Investigate who is financing the Pact cell in The Burgue" }
        });

        // ── Faerie / Pix Opening ───────────────────────────────
        Add(d, new DialogueNode
        {
            Id = "faerie_opening",
            Speaker = "Narrator",
            Portrait = "smuggler",
            Text = "You came to The Burgue with forty-seven others on a crossing that took eleven days. Two of them did not arrive. The Burgue offered you a room in a tenement on Black Row, a work permit stamped with three conditions, and a constable who explained the rules for fae in the city without meeting your eyes once.",
            AutoNext = "faerie_opening_2",
            SetFlags = new[] { "game_started", "faerie_path", "act1_complete", "visited_Apartment" }
        });

        Add(d, new DialogueNode
        {
            Id = "faerie_opening_2",
            Speaker = "Narrator",
            Portrait = "smuggler",
            Text = "You have survived two years in The Burgue by being careful, useful, and invisible. Tonight, someone killed a Pix in your building and the constabulary closed it as internal. They did not bother to ask you anything. That was their mistake.",
            AutoNext = "faerie_orin_room",
            SetFlags = new[] { "at_black_row", "visited_BlackRow" }
        });

        Add(d, new DialogueNode
        {
            Id = "faerie_orin_room",
            Speaker = "Narrator",
            Portrait = "smuggler",
            Text = "Orin's room is two floors above yours — was two floors above yours. The door is ajar. Inside: ordinary things. A sleeping mat, a tin cup, three careful letters folded under the mat. And on the windowsill: a small brass disc engraved with a sun and eight rays. A Pact symbol. Placed there, not left there. Someone left a message.",
            AutoNext = "faerie_neighbor",
            JournalEntry = "Pact symbol left in Orin's room. Deliberate placement. This isn't a random killing — it's a warning to the fae community. Someone wants us afraid.",
            JournalEntryTitle = "Orin's Room"
        });

        Add(d, new DialogueNode
        {
            Id = "faerie_neighbor",
            Speaker = "Neighbor",
            Portrait = "narrator",
            Text = "The Kobold next door opens her door an inch at your knock. She is old, her hands mapped with decades of touch-work. \"I saw him,\" she says, barely audible. \"The man who went to Orin's room. Before.\" She describes a slim man in a dark coat — a face that was too still. \"He was not angry. That was the worst of it. He was not angry at all.\"",
            AutoNext = "faerie_verity_call",
            JournalEntry = "A neighbor saw someone visit Orin's room before he died. Slim, dark coat, emotionless face. Not a rage killing. Calculated.",
            JournalEntryTitle = "The Witness"
        });

        Add(d, new DialogueNode
        {
            Id = "faerie_verity_call",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "You find a note slipped under your own door: Verity's handwriting, three words — 'Come. Now. Alone.' The building around you breathes, full of people who are also afraid, also quiet, also trying to be too small to be noticed. You are done being small.",
            AutoNext = "faerie_verity_meeting",
            JournalEntry = "Verity has called an emergency meeting. Something has broken open. Going to find her — she knows more than the constables closed in their report.",
            JournalEntryTitle = "Verity's Summons",
            SetFlags = new[] { "obj:Find Verity — she knows what happened to Orin" }
        });

        Add(d, new DialogueNode
        {
            Id = "faerie_verity_meeting",
            Speaker = "Verity",
            Portrait = "verity",
            Text = "She meets you in the alley behind the building, wings pulled close, voice just above a murmur. \"You found it. In his room.\" Not a question. \"The brass disc with the sun mark.\" She takes it from you before you can offer it. Turns it in her fingers. Closes her eyes.\n\n\"I have seen this mark on a man who visited this street three times in the past month. Each time, someone from our building disappeared. Orin was the third.\"",
            AutoNext = "faerie_verity_crane",
            SetFlags = new[] { "met_verity", "pact_symbol_seen" }
        });

        Add(d, new DialogueNode
        {
            Id = "faerie_verity_crane",
            Speaker = "Verity",
            Portrait = "verity",
            Text = "\"The man with the disc — I know his face. He is not from the Pact. He is from here. From The Burgue. A human. Old money, old cruelties.\" She lets the silence sit. \"He came to Councilman Crane's private entrance on Row and Wick. I have watched that building for thirty years. I know every face that enters it. This one — this one should not be there.\"",
            AutoNext = "faerie_crane_revelation",
            JournalEntry = "Verity has seen the man with the Pact disc entering Councilman Crane's private entrance. A human. Old money. Three visits — three disappearances from our building.",
            JournalEntryTitle = "The Man at Crane's Door",
            SetFlags = new[] { "faerie_pact_seen", "crane_investigated" }
        });

        Add(d, new DialogueNode
        {
            Id = "faerie_crane_revelation",
            Speaker = "Narrator",
            Portrait = "smuggler",
            Text = "Crane. The Councilman who pushed through the anti-fae residency laws. The man whose name appears in every constabulary report about 'Pix community disturbances' — always as complainant, never as suspect. You have been living a block from his constituency office for two years without knowing what moves through his back door.\n\nNow you know to look.",
            JournalEntry = "Crane is connected. Not just politically — operationally. Whatever is happening in this city, it leads to him. I need proof.",
            JournalEntryTitle = "Crane",
            SetFlags = new[] { "obj:Find proof of Crane's connection to the Pact cell" }
        });

        // ── Soldier Opening ────────────────────────────────────
        Add(d, new DialogueNode
        {
            Id = "soldier_opening",
            Speaker = "Narrator",
            Portrait = "soldier",
            Text = "You fought in the Tirnanoc campaign. You saw what the Pact War cost on both sides — the fae who died defending their homeland, the humans who died taking it, the orders that made no tactical sense until you realised they weren't designed to win, just to displace. Three years later, you still wake at four in the morning with your hands already reaching for a weapon.",
            AutoNext = "soldier_opening_2",
            SetFlags = new[] { "game_started", "soldier_path", "act1_complete", "visited_Apartment" }
        });

        Add(d, new DialogueNode
        {
            Id = "soldier_opening_2",
            Speaker = "Narrator",
            Portrait = "soldier",
            Text = "You know what war looks like. You know what it looks like when something is preparing to become one. The pattern in the Row murders is not criminal. It is tactical. Someone is mapping lines of fire.",
            AutoNext = "soldier_tactical_read",
            SetFlags = new[] { "at_carnival_row", "visited_CarnivalRow" }
        });

        Add(d, new DialogueNode
        {
            Id = "soldier_tactical_read",
            Speaker = "Narrator",
            Portrait = "soldier",
            Text = "You've been to the murder sites. Marked them on a mental map the way your sergeant taught you — terrain, sight lines, approach vectors. The three deaths form a triangle around the Row's largest gathering point. Not random. Not territorial. This is pre-operational reconnaissance. Someone is scouting the ground before a larger action.",
            AutoNext = "soldier_torin_meet",
            JournalEntry = "The three murder sites form a tactical triangle around the Row market. Pre-operational scouting. Someone is planning something larger than three killings.",
            JournalEntryTitle = "The Pattern"
        });

        Add(d, new DialogueNode
        {
            Id = "soldier_torin_meet",
            Speaker = "Torin",
            Portrait = "torin",
            Text = "The Trow man at the corner of Row and Wick sees you approaching and reads your walk the way you read his — not threat, not citizen. Veteran. He straightens slightly. \"Tirnanoc campaign?\" he asks. You nod. He exhales, something loosening in him. \"Third Trow Heavy, eastern front. I was there when the northern retreat happened. You were on that road.\"",
            AutoNext = "soldier_war_bond"
        });

        Add(d, new DialogueNode
        {
            Id = "soldier_war_bond",
            Speaker = "Torin",
            Portrait = "torin",
            Text = "\"I do not know why you're here. But the pattern you're looking at — I've been watching it too.\" He drops his voice. \"Trow who served see it. The others think it is violence. We know what preparation looks like.\" He pauses. \"My name is Torin. I unload ships now. I watch the Row. I will tell you what I have seen, if you tell me what you intend to do about it.\"",
            JournalEntry = "Torin — Trow veteran, Third Heavy. He's seen the same tactical pattern. He's been watching it for weeks. He'll talk, but wants to know I intend to act, not just investigate.",
            JournalEntryTitle = "Torin",
            SetFlags = new[] { "torin_helped", "obj:Speak with Torin — share what you know about the pattern" }
        });

        // ── Mima Opening ──────────────────────────────────────
        Add(d, new DialogueNode
        {
            Id = "mima_opening",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "The Apothecary at dawn. You have been preparing remedies since before sunrise — fever-breaks for the family in the flat above Wren's Passage, a sleep tincture for the Kobold elder whose dreams have turned bad, a wound wash for three names you don't know because they were brought to your door in the dark and you didn't ask.",
            AutoNext = "mima_opening_2",
            SetFlags = new[] { "game_started", "mima_path", "act1_complete", "visited_Apartment", "at_apothecary", "visited_Apothecary", "aofie_talked" }
        });

        Add(d, new DialogueNode
        {
            Id = "mima_opening_2",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "Aofie comes in at half past six, earlier than usual. She sets down a cloth bundle on the workbench without explanation. Inside: three crushed vials of your own making, recovered from a dead man's coat pocket. A Pix man. One of three who have died near the Row in the past two weeks. She met the family yesterday.",
            AutoNext = "mima_aofie_explains"
        });

        Add(d, new DialogueNode
        {
            Id = "mima_aofie_explains",
            Speaker = "Aofie Tsigani",
            Portrait = "aofie",
            Text = "\"He was coming to us,\" she says. \"The family says he was frightened. He bought the compounds — fever prevention, wound wash — because he expected trouble. He knew something was coming.\" She presses the bundle flat. \"Someone is using the Row murders to send a message to the community. The message is: you are not safe, even under protection.\"",
            AutoNext = "mima_choice",
            JournalEntry = "Aofie brought vials from a dead man's coat — my vials. He came to us expecting violence. The Row murders are targeted: whoever is doing this knows who uses our network.",
            JournalEntryTitle = "The Dead Man's Medicines"
        });

        Add(d, new DialogueNode
        {
            Id = "mima_choice",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "You have spent five years in this city being exactly useful enough to be tolerated. Healing the people the Burgue has decided are not worth healing. You know every family between here and Black Row. You know where people hide when they are frightened. You know what frightened looks like before it becomes desperate.",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "Go to the Row. Find out who is targeting people who use our network.",
                    NextId = "mima_active",
                    SetFlags = new[] { "mima_investigating" },
                    JournalEntry = "Going to the Row. I know these streets. I know who will talk to a healer who won't talk to a constable.",
                    JournalEntryTitle = "The Decision"
                },
                new DialogueChoice
                {
                    Text = "Warn the network first. Give people a chance to go quiet.",
                    NextId = "mima_warn_first",
                    SetFlags = new[] { "mima_warned_community" },
                    JournalEntry = "Sent word through three families to go quiet for now. Then I will go to the Row and find out what is happening.",
                    JournalEntryTitle = "Warn First"
                }
            }
        });

        Add(d, new DialogueNode
        {
            Id = "mima_active",
            Speaker = "Aofie Tsigani",
            Portrait = "aofie",
            RequireFlag = "mima_investigating",
            Text = "\"Be careful,\" Aofie says. It is not a warning she gives lightly — she hasn't warned you to be careful since you first came here, because you have always been careful. She means: more careful than usual. She means: this is different.",
            SetFlags = new[] { "obj:Go to Carnival Row — find who is targeting people who use the network" }
        });

        Add(d, new DialogueNode
        {
            Id = "mima_warn_first",
            Speaker = "Narrator",
            Portrait = "narrator",
            RequireFlag = "mima_warned_community",
            Text = "The messages go out through the morning's herb deliveries — folded into the paper wrapping, readable only by people who know the folding pattern. By midday, twelve families will have gone to ground. It will buy them days, maybe a week. You will use the time.",
            SetFlags = new[] { "obj:Go to Carnival Row — find who is targeting people who use the network" }
        });

        // ── Constable Opening ──────────────────────────────────
        Add(d, new DialogueNode
        {
            Id = "constable_opening",
            Speaker = "Narrator",
            Portrait = "inspector",
            Text = "Precinct 6. You came in early to finish the stack of incident reports from the Row — the usual: possession of unlicensed work permits, failure to register an address, three cases of 'suspected Pact sympathy' which translate to 'Pix family on the wrong street.' And then you found the file.",
            AutoNext = "constable_file_found",
            SetFlags = new[] { "game_started", "constable_path", "act1_complete", "visited_Apartment", "at_precinct6", "visited_Precinct6" }
        });

        Add(d, new DialogueNode
        {
            Id = "constable_file_found",
            Speaker = "Narrator",
            Portrait = "inspector",
            Text = "Misfiled under a property dispute from two years ago: an incident report for a witness statement regarding the Row murders. Filed by Officer Bottom. Marked 'resolved — no further action.' But the witness name is real. The statement is detailed and specific. And someone has written across the top — in handwriting that is not Bottom's — \"Do not pursue.\"",
            AutoNext = "constable_recognition",
            JournalEntry = "Found a suppressed witness statement about the Row murders — misfiled under a property case. Bottom filed it. Someone senior wrote 'Do not pursue.' This is not incompetence. This is interference.",
            JournalEntryTitle = "The Suppressed File"
        });

        Add(d, new DialogueNode
        {
            Id = "constable_recognition",
            Speaker = "Narrator",
            Portrait = "inspector",
            Text = "You wear this badge because you believed it meant something. You believed in the law the way some people believe in a god — not perfectly, but with conviction. Someone has been using your institution as a cover. That is not an inconvenience. That is a personal matter.",
            AutoNext = "constable_choice",
            SetFlags = new[] { "bottom_gave_intel", "knows_crane_name" }
        });

        Add(d, new DialogueNode
        {
            Id = "constable_choice",
            Speaker = "Narrator",
            Portrait = "inspector",
            Text = "You have options. File the file back where you found it and let it stay buried — career intact, conscience a problem for later. Or take the file and walk out of the precinct and find the witness yourself. The handwriting on the coversheet is the Duty Sergeant's. He'll notice the file is missing within the hour.",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "Take the file. Go find the witness.",
                    NextId = "constable_takes_file",
                    SetFlags = new[] { "constable_took_file" },
                    JournalEntry = "Took the file. The moment I walked out of the precinct with it I stopped being a reliable constable and started being something else. Not sure what yet.",
                    JournalEntryTitle = "The Decision"
                },
                new DialogueChoice
                {
                    Text = "Photograph the file in your memory — then file it back. Move quietly.",
                    NextId = "constable_silent",
                    JournalEntry = "Filed it back. Memorised the witness name: Mabel Sulleypond. And the location: Tetterby Hotel. I'll find her without the paper trail.",
                    JournalEntryTitle = "The Quiet Way"
                }
            }
        });

        Add(d, new DialogueNode
        {
            Id = "constable_takes_file",
            Speaker = "Narrator",
            Portrait = "inspector",
            Text = "You take the file. You put it inside your uniform, next to the badge you're no longer sure you're serving correctly. Outside, the Row is just beginning its morning — cart-wheels on cobblestones, the smell of tea and coal smoke, someone's child laughing. The city does not notice you have changed.",
            SetFlags = new[] { "obj:Find the witness — Mabel Sulleypond, Tetterby Hotel" }
        });

        Add(d, new DialogueNode
        {
            Id = "constable_silent",
            Speaker = "Narrator",
            Portrait = "inspector",
            Text = "You put the file back. You walk out of the precinct in full uniform, badge visible, nothing suspicious. In your pocket: a name. Mabel Sulleypond. Tetterby Hotel. You won't need the paper to find her. You've spent ten years finding people who don't want to be found.",
            SetFlags = new[] { "obj:Find the witness — Mabel Sulleypond, Tetterby Hotel" }
        });

        // ── Mabel testimony — Inspector investigation hook ────

        Add(d, new DialogueNode
        {
            Id = "mabel_check",
            RequireFlag = "bottom_gave_intel",
            FallbackId = "mabel_intro",
            Speaker = "Mabel Sulleypond",
            Portrait = "mabel",
            Text = "She clocks you before you reach the table. The drink in her hand goes still. \"Inspector,\" she says, very quietly. \"You've been to see Bottom. I can tell because you have the particular look of someone who has just discovered that a piece of paper they thought was lost was merely misfiled by someone who wanted it misfiled.\"",
            AutoNext = "mabel_testimony_2"
        });

        Add(d, new DialogueNode
        {
            Id = "mabel_testimony_2",
            Speaker = "Mabel Sulleypond",
            Portrait = "mabel",
            RequireFlag = "bottom_gave_intel",
            Text = "\"I wrote that statement in good faith. I gave it to the Sergeant on duty.\" Her voice is careful, even. \"I saw a man meeting a Pact agent near the Underneath entrance on Wharf Seven — three days before the first body was found. Republic coat, still face, like he was thinking about something far away. I described him to the Sergeant. Two days later the Sergeant told me I must have been mistaken.\"",
            AutoNext = "mabel_testimony_3"
        });

        Add(d, new DialogueNode
        {
            Id = "mabel_testimony_3",
            Speaker = "Mabel Sulleypond",
            Portrait = "mabel",
            RequireFlag = "bottom_gave_intel",
            Text = "She meets your eyes. \"He is not finished. Whatever he is planning — it ends at the Underneath. I am certain of it. That is where the access is. That is what he wants.\" She slides her glass aside. \"Go. And be careful. People who know what you now know have a way of becoming cases that are subsequently closed.\"",
            JournalEntry = "Mabel witnessed Orach/Crane meeting a Pact agent near the Underneath entrance on Wharf Seven — three days before the first killing. Her statement was suppressed by the Sergeant. Crane's target is the Underneath network.",
            JournalEntryTitle = "Mabel's Testimony",
            SetFlags = new[] { "mabel_testimony_given",
                               "obj:Find the Underneath — Crane is moving on the network. Go through Black Row." }
        });

        // ── Moonshadow follow-up — alliance confirmed ─────────

        // Entry point: requires both contacted AND dock ravens cleared as proof of intent
        Add(d, new DialogueNode
        {
            Id = "moonshadow_check",
            RequireFlag = "dock_ravens_defeated",
            FallbackId = "moonshadow_intro",
            Speaker = "Moonshadow Foxglove",
            Portrait = "moonshadow",
            Text = "She is waiting for you. Not in the same corner — she has moved, which means she is expecting you, which means someone told her. \"The docks,\" she says. \"That was you.\" It is not a question.",
            AutoNext = "moonshadow_alliance_confirms"
        });

        Add(d, new DialogueNode
        {
            Id = "moonshadow_alliance_confirms",
            Speaker = "Moonshadow Foxglove",
            Portrait = "moonshadow",
            RequireFlag = "dock_ravens_defeated",
            Text = "\"The Ravens who ran those docks were a liability. Violence for its own sake. Bad for the network, bad for the people we protect.\" A pause. \"You did something we would have done ourselves eventually. That makes you useful, which makes you someone worth trusting.\" She extends a hand. \"Moonshadow Foxglove. And now you have an alliance.\"",
            SetFlags = new[] { "moonshadow_allied", "obj:The Black Ravens are watching — use this carefully" }
        });

        // ── Post-combat NPC reactions ─────────────────────────

        // Torin on CarnivalRow — after thugs are cleared
        Add(d, new DialogueNode
        {
            Id = "market_torin_check",
            RequireFlag = "market_thugs_defeated",
            FallbackId = "market_torin",
            Speaker = "Torin",
            Portrait = "torin",
            Text = "Torin watches you approach. The tension in his shoulders is different now — less the wariness of someone waiting to be harassed, more the quiet of someone who has just seen a threat removed. \"Those men won't be back,\" he says simply. \"Word travels fast on the Row.\"",
            AutoNext = "market_torin_post_clear_2"
        });

        Add(d, new DialogueNode
        {
            Id = "market_torin_post_clear_2",
            Speaker = "Torin",
            Portrait = "torin",
            Text = "\"The Row breathes easier tonight. People noticed who made that happen.\" He inclines his head — a small, deliberate gesture. On the Row, gratitude is serious currency. He means it as such.",
            SetFlags = new[] { "torin_post_combat_talked" }
        });

        // Torin on Docklands — after ravens are cleared
        Add(d, new DialogueNode
        {
            Id = "dock_torin_post_check",
            RequireFlag = "dock_ravens_defeated",
            FallbackId = "dock_torin_check",
            Speaker = "Torin",
            Portrait = "torin",
            Text = "Torin is stacking crates when you approach. He straightens, and you see the taut line of his jaw relax slightly. \"Ravens won't bother the dock runs tonight.\" A long pause. \"Some of the families got through while the confusion lasted. I did not look too closely at the cargo manifests.\"",
            AutoNext = "dock_torin_post_clear_2"
        });

        Add(d, new DialogueNode
        {
            Id = "dock_torin_post_clear_2",
            Speaker = "Torin",
            Portrait = "torin",
            Text = "He meets your eyes. \"There are things a dock worker sees and things a dock worker does not see. I have practiced the second skill longer than the first. It has its uses.\"",
            SetFlags = new[] { "dock_torin_post_combat_talked" }
        });

        // Verity — testimony delivery (tourmaline_testimony_hidden path)
        Add(d, new DialogueNode
        {
            Id = "verity_testimony_delivery",
            RequireFlag = "tourmaline_testimony_hidden",
            FallbackId = "verity_blackrow_check",
            RequireNotFlag = "verity_testimony_received",
            Speaker = "Verity",
            Portrait = "verity",
            Text = "She takes the oilcloth bundle without asking what it is. She unwraps it partway, reads a single line, re-wraps it. \"Tourmaline's hand,\" she says simply. A long pause. \"Three years of this city's grief in a notebook.\" She tucks it inside her coat. \"I know where to put it. No one will find it who isn't supposed to.\"",
            AutoNext = "verity_testimony_delivery_2",
            SetFlags = new[] { "verity_testimony_received" }
        });

        Add(d, new DialogueNode
        {
            Id = "verity_testimony_delivery_2",
            Speaker = "Verity",
            Portrait = "verity",
            Text = "\"Tell Tourmaline: it is safe. She can stop being afraid in that particular direction.\" She pauses. \"The other directions — those I cannot help with. But this one, yes.\"",
            SetFlags = new[] { "obj:Return to Tourmaline — the testimonies are safe" }
        });

        // Verity — after Marrok cleared from BlackRow
        Add(d, new DialogueNode
        {
            Id = "verity_blackrow_check",
            RequireFlag = "marrok_blackrow_defeated",
            FallbackId = "verity_blackrow",
            Speaker = "Verity",
            Portrait = "verity",
            Text = "Verity stands near the building's entrance, her wings half-furled the way they do when she's been anxious and is only now letting herself relax. \"The children came back out,\" she says quietly. \"Three families who'd been hiding since the Marrok appeared. They came out when they heard it was gone.\"",
            AutoNext = "verity_blackrow_post_clear_2"
        });

        Add(d, new DialogueNode
        {
            Id = "verity_blackrow_post_clear_2",
            Speaker = "Verity",
            Portrait = "verity",
            Text = "\"There is a phrase in Tirnanoc — roughly, 'the door that opens again.' For a space that was closed to return to use.\" She looks at you steadily. \"You made that possible. I won't forget.\"",
            SetFlags = new[] { "verity_post_combat_talked", "obj:Continue deeper into The Burgue" }
        });

        // ── Brannagh — Journalist, Finistere Crossing ─────────
        // Chain: brannagh_check → brannagh_pre_delivery → brannagh_idle
        //   brannagh_check:        RequireFlag=brannagh_delivery_done → post-run scene
        //   brannagh_pre_delivery: RequireFlag=tourmaline_testimony_sent → delivery scene
        //   brannagh_idle:         ambient / no quest active

        Add(d, new DialogueNode
        {
            Id = "brannagh_check",
            RequireFlag = "brannagh_delivery_done",
            FallbackId = "brannagh_pre_delivery",
            Speaker = "Brannagh",
            Portrait = "human",
            Text = "\"The story ran this morning,\" Brannagh says, folding today's sheet of newsprint and tucking it under her arm. \"Three witnesses named. Two more who wouldn't go on record are considering it now that others have. It's the way these things go — the first voice is the hardest.\"",
            AutoNext = "brannagh_post_run"
        });

        Add(d, new DialogueNode
        {
            Id = "brannagh_post_run",
            Speaker = "Brannagh",
            Portrait = "human",
            Text = "\"Tourmaline did something brave. So did you, bringing it this far. I don't put journalists in my stories as a rule — but consider your name remembered.\" She returns to the crossing, pen moving.",
            SetFlags = new[] { "obj:The story runs in the press — Carnival Row will not be easily silenced" }
        });

        Add(d, new DialogueNode
        {
            Id = "brannagh_pre_delivery",
            RequireFlag = "tourmaline_testimony_sent",
            FallbackId = "brannagh_idle",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "A woman in a grey coat watches the crossing from under the colonnade, making marks in a small notebook. She notices you noticing her.",
            AutoNext = "brannagh_delivery"
        });

        Add(d, new DialogueNode
        {
            Id = "brannagh_delivery",
            Speaker = "Brannagh",
            Portrait = "human",
            Text = "\"You have the look of someone carrying something that ought to be in print.\" She closes the notebook. Her eyes are careful, editor's eyes — weighing everything. \"I'm Brannagh. I write what the Illustrated Chronicle won't, and a few things they probably should. If you have what I think you have — bring it out slowly. There are constables on the second colonnade.\"",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "Hand her the rolled testimony pages.",
                    NextId = "brannagh_receives"
                },
                new DialogueChoice
                {
                    Text = "Not yet. I'm not sure I trust you.",
                    NextId = "brannagh_caution"
                }
            }
        });

        Add(d, new DialogueNode
        {
            Id = "brannagh_receives",
            Speaker = "Brannagh",
            Portrait = "human",
            Text = "She takes the roll without unrolling it — a professional gesture that says she knows exactly what it is. \"First-hand witness accounts. From survivors, not rumour.\" Her voice drops lower. \"These will run. I'll see to it personally. The kind of story that leaves a mark — the Chronicle will have to follow or look like cowards.\" She tucks the pages inside her coat. \"Tourmaline was right to send you.\"",
            SetFlags = new[] { "brannagh_delivery_done", "obj:The testimonies are in safe hands — the story will run" },
            AutoNext = "brannagh_aftermath"
        });

        Add(d, new DialogueNode
        {
            Id = "brannagh_aftermath",
            Speaker = "Brannagh",
            Portrait = "human",
            Text = "She gives you a card — no name printed, just a street address near the Lamplighter Press. \"If you find anything else worth printing, you know where to leave word. The Burgue has enough silence. It doesn't need more.\" She turns back to her notebook and the crossing, once more simply a woman watching carriages.",
            SetFlags = new[] { "press_contact_made" }
        });

        Add(d, new DialogueNode
        {
            Id = "brannagh_caution",
            Speaker = "Brannagh",
            Portrait = "human",
            Text = "\"Smart.\" She doesn't look offended. \"Ask the publican at the Lamplighter Inn — Oswyn, he runs the back room — he'll vouch for me. When you're ready, I'll be here most evenings.\" She tips her head toward the fountain. \"The water here is very good. Very worth standing near.\"",
        });

        Add(d, new DialogueNode
        {
            Id = "brannagh_idle",
            Speaker = "Brannagh",
            Portrait = "human",
            Text = "A woman in a grey coat watches Finistere Crossing from under the colonnade, making small notes in a battered notebook. She glances up once, deciding you're not her story, and returns to her work.",
            Choices = new List<DialogueChoice>
            {
                new DialogueChoice
                {
                    Text = "\"What are you writing?\"",
                    NextId = "brannagh_idle_chat"
                },
                new DialogueChoice
                {
                    Text = "Leave her to it.",
                    NextId = "brannagh_idle_dismiss"
                }
            }
        });

        Add(d, new DialogueNode
        {
            Id = "brannagh_idle_chat",
            Speaker = "Brannagh",
            Portrait = "human",
            Text = "\"The crossing,\" she says, without irony. \"Who crosses, who doesn't, who pretends they don't see whom. You'd be surprised how much of The Burgue's politics happens in the space between one side of a street and the other.\" She looks back at her notebook. \"Nothing for you today. Come back if that changes.\"",
        });

        Add(d, new DialogueNode
        {
            Id = "brannagh_idle_dismiss",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "You leave the journalist to her observations. Whatever she's watching for, it isn't you — yet.",
        });

        return d;
    }

    private static void Add(Dictionary<string, DialogueNode> d, DialogueNode node) => d[node.Id] = node;
}
