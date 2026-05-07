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
            SetFlags = new[] { "game_started" }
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
            Text = "Carnival Row by evening. The gas lamps throw amber halos through coal smoke and faerie dust. Humans and Pix and Trow press together at market stalls selling remedies, charms, black-market papers, and steaming food that smells of somewhere else. The Row is alive in a way the rest of the city isn't — desperate, brilliant, unextinguished.",
            AutoNext = "market_torin",
            SetFlags = new[] { "at_carnival_row" }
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
            Text = "Dawn. The Docklands smell of salt and machine oil and something rotting that nobody ever traces to its source. The Crumble River is pewter under low cloud. Cranes stand like iron herons along the wharf. The workers come in all shapes and kinds here — this is one of the few places in the city where a Trow can find honest labour.",
            AutoNext = "dock_torin_check",
            SetFlags = new[] { "at_docklands" }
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
            Text = "The Black Row. Not Carnival Row — that's the market strip, the tourist edge. The Black Row is three streets deeper, where the buildings list like tired men, where seven families share what was built for one, where children with wings too weak to carry them play in the mud between tenements. The city the official maps don't show.",
            AutoNext = "verity_blackrow",
            SetFlags = new[] { "at_black_row" }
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
                }
            }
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
            Text = "The Underneath. You descend through the coal cellar in Blackthorn Alley, through layers of foundation and filled-in basements, into something that feels older than the city above it. The tunnels are bricked, careful, precisely built — not a mining dig but an act of architecture. Your father made something beautiful down here.",
            AutoNext = "underneath_atmosphere",
            SetFlags = new[] { "at_underneath" }
        });

        Add(d, new DialogueNode
        {
            Id = "underneath_atmosphere",
            Speaker = "Narrator",
            Portrait = "narrator",
            Text = "At intervals, amber lanterns hang on iron hooks — the same style as the one at Verity's stall. Someone has been maintaining these. The walls bear markings: direction signs in Pix script, Trow pictographs, human letters, Kobold touch-marks. Every language in the city, mapped onto stone.",
            AutoNext = "underneath_torin_or_alone"
        });

        Add(d, new DialogueNode
        {
            Id = "underneath_torin_or_alone",
            Speaker = "Narrator",
            Portrait = "narrator",
            RequireFlag = "torin_helped",
            FallbackId = "underneath_alone",
            Text = "Torin walks ahead of you, his bulk somehow fitting the tunnels perfectly — like he was built for this space. \"My people used to live underground, in the northern mountains. Before the expansion. Before the wars.\" He runs a hand along the wall. \"Your father used Trow construction methods here. He must have had help.\"",
            AutoNext = "underneath_junction"
        });

        Add(d, new DialogueNode
        {
            Id = "underneath_alone",
            Speaker = "Mira",
            Portrait = "mira",
            RequireNotFlag = "torin_helped",
            Text = "You move through the tunnels using the map. Your father's handwriting guides you: 'Step up here — uneven stone.' 'Lamp check: should burn blue if the air is good.' 'Mind your head at the crow junction.' You feel, impossibly, like he's with you.",
            AutoNext = "underneath_junction"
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

        // ─── FINAL MONOLOGUE (all paths) ───
        Add(d, new DialogueNode
        {
            Id = "final_monologue",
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

        return d;
    }

    private static void Add(Dictionary<string, DialogueNode> d, DialogueNode node) => d[node.Id] = node;
}
