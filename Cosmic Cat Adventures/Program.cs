using static System.Net.Mime.MediaTypeNames;

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("    _                ___       _.--.\r\n    \\`.|\\..----...-'`   `-._.-'_.-'`\r\n    /  ' `         ,       __.--'\r\n    )/' _/     \\   `-_,   /\r\n    `-'\" `\"\\_  ,_.-;_.-\\_ ',     \r\n        _.-'_./   {_.'   ; /\r\n       {_.-``-'         {_/");
Console.WriteLine("  ______                 _           ______           \r\n / _____)               (_)         / _____)     _    \r\n| /      ___   ___ ____  _  ____   | /      ____| |_  \r\n| |     / _ \\ /___)    \\| |/ ___)  | |     / _  |  _) \r\n| \\____| |_| |___ | | | | ( (___   | \\____( ( | | |__ \r\n \\______)___/(___/|_|_|_|_|\\____)   \\______)_||_|\\___)\r\n                                                      ");
Console.ForegroundColor = ConsoleColor.White;
Console.WriteLine("____ ___  _  _ ____ _  _ ___ _  _ ____ ____ ____ \r\n|__| |  \\ |  | |___ |\\ |  |  |  | |__/ |___ [__  \r\n|  | |__/  \\/  |___ | \\|  |  |__| |  \\ |___ ___] \r\n                                                 ");

Thread.Sleep(1000);
Console.WriteLine("You're a cat named...\nEnter your name:");
string catName = Console.ReadLine();
Console.WriteLine("You're a cat named " + catName + "!\n");

Thread.Sleep(1000);
Console.WriteLine("You're currently laying in the floor of your house, taking some sun light\nYour human is next to you, they're using their magic mini plank of wood (you don't know what it is actually).\nThey put the plank away and walks towards you, you don't want to be bothered, so you run away.\nWhile walking, you encounter a super black shadow, you hesitate, this is giving you shivers and then you decide...\n");
Thread.Sleep(1000);
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("a. Walk way\nb. Walk into the shadow");
Console.WriteLine("Type a or b:");
string input1  = Console.ReadLine();
Console.ForegroundColor = ConsoleColor.White;
if (input1 == "a")
{
    Thread.Sleep(1000);
    Console.WriteLine("You decide to walk away from the shadow and decide to drink some water.");
    Thread.Sleep(1000);
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine(" _____ _   _  _____   _____ _   _______ \r\n|_   _| | | ||  ___| |  ___| \\ | |  _  \\\r\n  | | | |_| || |__   | |__ |  \\| | | | |\r\n  | | |  _  ||  __|  |  __|| . ` | | | |\r\n  | | | | | || |___  | |___| |\\  | |/ / \r\n  \\_/ \\_| |_/\\____/  \\____/\\_| \\_/___/  \r\n                                        \r\n                                        ");
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("Type E to exit");
    string inputExit = Console.ReadLine();
    if (inputExit == "e")
    {
        Environment.Exit(0);
    }
}
else if (input1 == "b")
{
    Thread.Sleep(1000);
    Console.WriteLine("You decide to walk into the abnormal black shadow. As soon as your paw touches the shadow you get into a colorful warp that at the end has a light\nYou go into the light direction and when you reaches the light you see yourself in another planet where everything is purple.\nYou decide to...\n");
    Thread.Sleep(1000);
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("a. Walk around\nb. Sleep");
    Console.WriteLine("Type a or b:");
    string input2 = Console.ReadLine();
    Console.ForegroundColor = ConsoleColor.White;
    if (input2 == "a")
    {
        Thread.Sleep(1000);
        Console.WriteLine("You want to return your home as soon as possible, so you decide walk around and explore your surroundings.\nWhile walking you pass by some type of saloon. This saloon seems busy, maybe someone in there can help you.\nYou decide to...\n");
        Thread.Sleep(1000);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("a. Go into the saloon\nb. Ignore the saloon");
        Console.WriteLine("Type a or b:");
        string input3 = Console.ReadLine();
        Console.ForegroundColor = ConsoleColor.White;
        if (input3 == "a")
        {
            Thread.Sleep(1000);
            Console.WriteLine("You decide to go into the saloon talk with someone and maybe get some help.\nAs soon as you step in, everyone looks at you with a suprised and scared face. Those people are also purple, like everything else.\nThe people of these planet are tall, without hair, big eyes and less fingers, they are different from your human.\nYou meow for help, nobody corresponds, everyone are still just looking at you. So then you decide to...\n");
            Thread.Sleep(1000);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("a. Walk in and continue meowing\nb. Attack someone");
            Console.WriteLine("Type a or b:");
            string input4 = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.White;
            if (input4 == "a")
            {
                Thread.Sleep(1000);
                Console.WriteLine("As no one react, you decide to walk in the saloon. As more steps you take, the people eyes follow you. You're scared, you don't know what those people are capable of.\nAs you walk, somebody approches you, you puff your tail. They crouches down to pet you, you allow it.\n They start to make some happy noises, as soon everyone else listens their noises, they approach you and starts to pet you.\nYou like the pets so much that you start purring, they are startled by the noise you make.\nYou notice that they stopped petting you. You decide to...\n");
                Thread.Sleep(1000);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("a. Pass through someone's leg\nb. Show your belly");
                Console.WriteLine("Type a or b:");
                string input5 = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.White;
                if (input5 == "a")
                {
                    Thread.Sleep(1000);
                    Console.WriteLine("You pass through someone's leg, showing your friendly nature. Their surprise quickly turns into a warm smile. Others notice the positive interaction and start to approach you with curiosity.\nNow, you face a choice:\n");
                    Thread.Sleep(1000);
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("a. Rub against more legs, spreading affection to others.\nb.");
                    Console.WriteLine("Type a or b:");
                    Console.WriteLine("Type E to exit");
                    string input6 = Console.ReadLine();
                    Console.ForegroundColor = ConsoleColor.White;
                    if (input6 == "a")
                    {
                        Thread.Sleep(1000);
                        Console.WriteLine("You decide to spread more affection and happiness among the purple inhabitants of this planet. You gracefully move from person to person, rubbing against their legs and purring contentedly.\nThe initial tension in the saloon melts away as the warm feeling of camaraderie envelops everyone.\nWith each gentle touch, the people's fear dissipates, and they begin to embrace your presence with open arms – or rather, with open hands.\nLaughter and joy fill the air as they realize that you're just a friendly cosmic cat looking for a way back home.\nAs you continue to make friends, you notice a peculiar glow emanating from a corner of the saloon. Curiosity piques your feline instincts, and you decide to investigate.\nMeandering through the crowd, you follow the soft luminescence until you reach a hidden portal, shimmering with mysterious energy.\nAt that moment, you have another choice:\n");
                        Thread.Sleep(1000);
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("a. Leap into the portal, hoping it might take you back home.\n b. Stay with your new purple friends a little longer, enjoying the newfound bond before considering your next move.");
                        Console.WriteLine("Type a or b:");
                        Console.WriteLine("Type E to exit");
                        string input7 = Console.ReadLine();
                        Console.ForegroundColor = ConsoleColor.White;
                        if (input7 == "a")
                        {
                            Thread.Sleep(1000);
                            Console.WriteLine("With a mixture of hope and uncertainty, you summon the courage to take a leap of faith into the portal. You glance back at your new purple friends, who give you encouraging nods and smiles.\nThey understand that you must follow your instincts and pursue the path that might lead you back to where you belong.\nAs you dive into the colorful vortex, a rush of energy surrounds you, and your surroundings blur into a kaleidoscope of lights and patterns. You feel a sense of weightlessness, as if you are floating through time and space.\nThe journey through the portal is both thrilling and unnerving, but you hold onto the belief that it will lead you back to your familiar home.\nAfter what seems like an eternity, the swirling colors start to subside, and you find yourself in a place that feels strangely familiar.\nYou recognize the scent of your own house, the warmth of the sun shining through the windows, and there, next to you, is your human, holding the magic mini plank of wood once again.\n\nYou've returned!\n\nYour human looks at you in amazement, having no idea about your cosmic adventure. You can't help but purr with relief and joy, feeling grateful to be back in the comfort of your home.\nFrom that day on, you cherish the memory of your cosmic adventure, knowing that even in the vastness of the universe, there are friends to be made and extraordinary experiences to be had.\nAnd while you may be a simple house cat, you'll always be a cosmic explorer at heart.\n");
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine(" _____ _   _  _____   _____ _   _______ \r\n|_   _| | | ||  ___| |  ___| \\ | |  _  \\\r\n  | | | |_| || |__   | |__ |  \\| | | | |\r\n  | | |  _  ||  __|  |  __|| . ` | | | |\r\n  | | | | | || |___  | |___| |\\  | |/ / \r\n  \\_/ \\_| |_/\\____/  \\____/\\_| \\_/___/  \r\n                                        \r\n                                        ");
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine("Type E to exit");
                            string inputExit = Console.ReadLine();
                            if (inputExit == "e")
                            {
                                Environment.Exit(0);
                            }
                        }
                        else if (input7 == "b")
                        {
                            Thread.Sleep(1000);
                            Console.WriteLine("You stay with your new purple friends, cherishing the bond you've formed. Days turn into weeks, and your connection deepens.\nWhile you wonder about returning home, you embrace this remarkable journey of friendship and self-discovery.\nOne day, you spot a faint, glowing portal on the horizon. Another choice presents itself.\nNow, you face a decision:\n");
                            Thread.Sleep(1000);
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("a. Bid farewell and leap into the portal, hoping it leads you home.\nb. Stay with your friends, knowing home is wherever there's love and acceptance.");
                            Console.WriteLine("Type a or b:");
                            string input8 = Console.ReadLine();
                            Console.ForegroundColor = ConsoleColor.White;
                            if (input8 == "a")
                            {
                                Thread.Sleep(1000);
                                Console.WriteLine("With a mix of excitement and sadness, you say goodbye to your purple friends. You approach the glowing portal, taking a deep breath before leaping into its swirling colors.\nThe rush of energy envelops you as you journey through the cosmic unknown.\nAs the colors subside, you find yourself back in your house with your human. Relief and joy fill your heart as you realize you're finally home.\n You curl up next to your human, grateful for the incredible adventure and the memories you've made.\nThough you've left your purple friends behind, you know that home is where love and acceptance reside.\nAs you drift off to sleep, you cherish the knowledge that the universe is full of wonders and endless possibilities for future cosmic cat adventures.\n");
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine(" _____ _   _  _____   _____ _   _______ \r\n|_   _| | | ||  ___| |  ___| \\ | |  _  \\\r\n  | | | |_| || |__   | |__ |  \\| | | | |\r\n  | | |  _  ||  __|  |  __|| . ` | | | |\r\n  | | | | | || |___  | |___| |\\  | |/ / \r\n  \\_/ \\_| |_/\\____/  \\____/\\_| \\_/___/  \r\n                                        \r\n                                        ");
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.WriteLine("Type E to exit");
                                string inputExit = Console.ReadLine();
                                if (inputExit == "e")
                                {
                                    Environment.Exit(0);
                                }
                            }
                            else if (input8 == "b")
                            {
                                Thread.Sleep(1000);
                                Console.WriteLine("You make your choice with a sense of contentment in your heart. You decide to stay with your purple friends, knowing that home is wherever there's love and acceptance.\nThis extraordinary chapter of your life has taught you that bonds of friendship can transcend galaxies, and you've found a place where you truly belong.\nAs you continue to share laughs, play games, and enjoy the company of your new friends, you realize that life is a series of cosmic adventures, and each moment holds its own magic.\nWhile the thought of your human and familiar house still lingers, you find solace in the warmth of your purple community.\nTogether, you explore the wonders of the purple planet, embarking on new and exciting escapades.\nEvery day becomes an opportunity to learn, grow, and cherish the joy of being part of something greater than yourself.\nIn the end, you discover that the true essence of home lies not just in a physical place, but in the connections you forge and the love you share.\nAnd so, with your tail held high and your heart full, you embrace your cosmic cat adventures with open paws, knowing that you've found your place among the stars.\n");
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine(" _____ _   _  _____   _____ _   _______ \r\n|_   _| | | ||  ___| |  ___| \\ | |  _  \\\r\n  | | | |_| || |__   | |__ |  \\| | | | |\r\n  | | |  _  ||  __|  |  __|| . ` | | | |\r\n  | | | | | || |___  | |___| |\\  | |/ / \r\n  \\_/ \\_| |_/\\____/  \\____/\\_| \\_/___/  \r\n                                        \r\n                                        ");
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.WriteLine("Type E to exit");
                                string inputExit = Console.ReadLine();
                                if (inputExit == "e")
                                {
                                    Environment.Exit(0);
                                }
                            }
                        }
                    }
                }
                else if (input5 == "b")
                {
                    Thread.Sleep(1000);
                    Console.WriteLine("Seeing the surprised and cautious reaction of the purple beings around you, you decide to take a different approach.\nRemembering how cats show vulnerability and trust by displaying their belly, you lie on your back and show your belly to the inhabitants of the purple planet.\nThe purple beings look at you with curiosity and slowly approach.\nSome of them reach out to touch your belly, but you subtly recoil, indicating that you're not comfortable with the unexpected touch.\nUnderstanding your response, the purple beings stop and respect your need for personal space.\nThey smile and continue to observe you in a friendly manner, but without attempting to get closer again.\nWith time, the initial tension dissipates, and you and the purple beings start to understand each other better.\nThey realize that you are a curious and friendly creature, but that you require space and respect.\nIn return, you learn to respect their differences and understand their forms of communication.\nAs the bond between you and the purple beings grows, you decide to stay with your new friends a little longer, cherishing the newfound connection before considering your next move.\nNow, you face a decision:\n");
                    Thread.Sleep(1000);
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("a. Continue your journey with your new purple friends, exploring the planet and strengthening the bond of friendship.\nb. Begin a search to find a way back to your own world, carrying with you the memories and lessons learned from your cosmic adventures.");
                    Console.WriteLine("Type a or b:");
                    string input6 = Console.ReadLine();
                    Console.ForegroundColor = ConsoleColor.White;
                    if (input6 == "a")
                    {
                        Thread.Sleep(1000);
                        Console.WriteLine("Embrace the extraordinary journey with your new purple friends.\nTogether, you explore the vibrant landscapes and encounter fascinating inhabitants.\nThe bond of friendship strengthens as you share stories and experiences.\nWhile the desire to return home remains, the warmth of acceptance on the purple planet makes it feel like a second home.\nThe cosmos holds endless possibilities, and with your newfound companions, you're ready for any adventure that comes your way.\n");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine(" _____ _   _  _____   _____ _   _______ \r\n|_   _| | | ||  ___| |  ___| \\ | |  _  \\\r\n  | | | |_| || |__   | |__ |  \\| | | | |\r\n  | | |  _  ||  __|  |  __|| . ` | | | |\r\n  | | | | | || |___  | |___| |\\  | |/ / \r\n  \\_/ \\_| |_/\\____/  \\____/\\_| \\_/___/  \r\n                                        \r\n                                        ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("Type E to exit");
                        string inputExit = Console.ReadLine();
                        if (inputExit == "e")
                        {
                            Environment.Exit(0);
                        }
                    }
                    else if (input6 == "b")
                    {
                        Thread.Sleep(1000);
                        Console.WriteLine("With a heavy heart, you bid farewell to your purple friends, cherishing the memories and lessons learned from your cosmic adventures.\nDetermined to find a way back home, you embark on a journey through the cosmos.\nAlong the way, you encounter celestial wonders and diverse beings, each offering guidance and wisdom.\nReflecting on the meaning of home, you decide to step through an ancient cosmic portal, knowing that wherever you end up, you carry the essence of the purple planet within you.\nYour cosmic journey continues, filled with new horizons and endless possibilities.\nHome is not just a place—it's a feeling of belonging and discovery in the vast universe.\n");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine(" _____ _   _  _____   _____ _   _______ \r\n|_   _| | | ||  ___| |  ___| \\ | |  _  \\\r\n  | | | |_| || |__   | |__ |  \\| | | | |\r\n  | | |  _  ||  __|  |  __|| . ` | | | |\r\n  | | | | | || |___  | |___| |\\  | |/ / \r\n  \\_/ \\_| |_/\\____/  \\____/\\_| \\_/___/  \r\n                                        \r\n                                        ");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("Type E to exit");
                        string inputExit = Console.ReadLine();
                        if (inputExit == "e")
                        {
                            Environment.Exit(0);
                        }
                    }
                }
            }
            else if (input4 == "b")
            {
                Thread.Sleep(1000);
                Console.WriteLine("You attack someone in fear and frustration, and the atmosphere in the saloon quickly turns tense and chaotic.\nThe purple beings, startled and upset, chase after you, their footsteps echoing through the bustling establishment.\nYou dart through the crowded space, knocking over a few objects in your path, as you try to evade their pursuit. Your heart pounds in your chest as you search for an escape route, and your senses are on high alert.\nThe fear and adrenaline coursing through your body drive you to run faster than you ever have before.\nThe once friendly faces of the purple beings are now filled with worry and anger as they try to apprehend you.\nAmidst the commotion, you spot a flickering light in a corner of the saloon. It's a portal, similar to the one you encountered before.\nWithout a second thought, you leap into it, hoping it will transport you away from the purple planet and the trouble you caused.\nThe swirling colors of the portal whirl around you as you're taken on a wild and turbulent journey through space.\nYour surroundings seem to blur and twist, and you feel a mix of fear and regret for your actions.\nYou realize that your aggression only brought more trouble, and you should have tried to communicate and understand the beings around you.\nFinally, the swirling colors subside, and you find yourself back in your own house, next to your human and their magic mini plank of wood.\nYour human looks concerned, sensing that something happened during your cosmic adventure. You meow softly, seeking comfort and understanding from your human.\nAs they stroke your fur, you feel a mix of relief and remorse.\nYou've learned a valuable lesson about the importance of empathy, communication, and choosing kindness in unfamiliar and challenging situations.\nAs you settle down to rest, you vow to approach future cosmic cat adventures with a more thoughtful and compassionate attitude.\nYour experiences have taught you that even in the vastness of the universe, kindness and understanding are powerful tools that can bridge the gaps between different worlds.\n");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(" _____ _   _  _____   _____ _   _______ \r\n|_   _| | | ||  ___| |  ___| \\ | |  _  \\\r\n  | | | |_| || |__   | |__ |  \\| | | | |\r\n  | | |  _  ||  __|  |  __|| . ` | | | |\r\n  | | | | | || |___  | |___| |\\  | |/ / \r\n  \\_/ \\_| |_/\\____/  \\____/\\_| \\_/___/  \r\n                                        \r\n                                        ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Type E to exit");
                string inputExit = Console.ReadLine();
                if (inputExit == "e")
                {
                    Environment.Exit(0);
                }
            }
        }
        else if (input3 == "b")
        {
            Thread.Sleep(1000);
            Console.WriteLine("Ignoring the saloon, you focus on finding a way back home.\nAs you explore the purple planet, you encounter fascinating creatures and surreal landscapes.\nAs the sun sets, you find a cozy spot by the purple lake.\nFeeling a sense of tranquility, you face the next decision:\n");
            Thread.Sleep(1000);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("a. Curl up under the shimmering purple tree for the night, hoping for insight in the serene surroundings.\nb. Press on through the night, searching for a portal or assistance on your journey back.");
            Console.WriteLine("Type a or b:");
            Console.WriteLine("Type E to exit");
            string input4 = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.White;
            if (input4 == "a")
            {
                Thread.Sleep(1000);
                Console.WriteLine("You decide to rest and soon fall into a deep sleep.\nIn your dreams, you have incredible cosmic adventures, exploring mesmerizing landscapes and meeting friendly creatures.\nUpon waking up, you realize it was all a dream.\nYou're back in your house, basking in the sun with your human companion nearby.\nAlthough the purple planet was just a dream, the memories linger, and you feel grateful for the magical imagination that allows you to embark on extraordinary journeys, even within the comfort of your own home.\n");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(" _____ _   _  _____   _____ _   _______ \r\n|_   _| | | ||  ___| |  ___| \\ | |  _  \\\r\n  | | | |_| || |__   | |__ |  \\| | | | |\r\n  | | |  _  ||  __|  |  __|| . ` | | | |\r\n  | | | | | || |___  | |___| |\\  | |/ / \r\n  \\_/ \\_| |_/\\____/  \\____/\\_| \\_/___/  \r\n                                        \r\n                                        ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Type E to exit");
                string inputExit = Console.ReadLine();
                if (inputExit == "e")
                {
                    Environment.Exit(0);
                }
            }
            else if (input4 == "b")
            {
                Thread.Sleep(1000);
                Console.WriteLine("With determination in your heart, you press on through the night, searching for a portal to return home.\nFollowing a faint glow, you discover an ancient structure.\nAs you touch it, a portal materializes.\nFaced with a choice, you take a moment to reflect on the incredible journey.\nMemories of your human companion and cozy home flood your mind.\nFinally, you decide. With a deep breath, you step through the portal.\nColors swirl around you, and when they dissipate, you're back in your house, basking in the warm sun.\nYour human companion looks down at you with joy.\nYou've made it home, carrying cherished memories from your cosmic adventure.\nAs you curl up, content, you know that home is not just a place—it's a feeling of love and acceptance.\nYour cosmic cat adventures have come to an end, but the universe still holds endless possibilities.\nYou're ready for whatever comes next, knowing you've found your place in this extraordinary cosmos.\n");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(" _____ _   _  _____   _____ _   _______ \r\n|_   _| | | ||  ___| |  ___| \\ | |  _  \\\r\n  | | | |_| || |__   | |__ |  \\| | | | |\r\n  | | |  _  ||  __|  |  __|| . ` | | | |\r\n  | | | | | || |___  | |___| |\\  | |/ / \r\n  \\_/ \\_| |_/\\____/  \\____/\\_| \\_/___/  \r\n                                        \r\n                                        ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Type E to exit");
                string inputExit = Console.ReadLine();
                if (inputExit == "e")
                {
                    Environment.Exit(0);
                }
            }
        }
    }
    else if (input2 == "b")
    {
        Thread.Sleep(1000);
        Console.WriteLine("You decide to rest and soon fall into a deep sleep.\nIn your dreams, you have incredible cosmic adventures, exploring mesmerizing landscapes and meeting friendly creatures.\nUpon waking up, you realize it was all a dream.\nYou're back in your house, basking in the sun with your human companion nearby.\nAlthough the purple planet was just a dream, the memories linger, and you feel grateful for the magical imagination that allows you to embark on extraordinary journeys, even within the comfort of your own home.\n");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(" _____ _   _  _____   _____ _   _______ \r\n|_   _| | | ||  ___| |  ___| \\ | |  _  \\\r\n  | | | |_| || |__   | |__ |  \\| | | | |\r\n  | | |  _  ||  __|  |  __|| . ` | | | |\r\n  | | | | | || |___  | |___| |\\  | |/ / \r\n  \\_/ \\_| |_/\\____/  \\____/\\_| \\_/___/  \r\n                                        \r\n                                        ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Type E to exit");
        string inputExit = Console.ReadLine();
        if (inputExit == "e")
        {
            Environment.Exit(0);
        }
    }
}
else
{
    Thread.Sleep(1000);
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine(" _____ _   _  _____   _____ _   _______ \r\n|_   _| | | ||  ___| |  ___| \\ | |  _  \\\r\n  | | | |_| || |__   | |__ |  \\| | | | |\r\n  | | |  _  ||  __|  |  __|| . ` | | | |\r\n  | | | | | || |___  | |___| |\\  | |/ / \r\n  \\_/ \\_| |_/\\____/  \\____/\\_| \\_/___/  \r\n                                        \r\n                                        ");
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("Type E to exit");
    string inputExit = Console.ReadLine();
    if (inputExit == "e")
    {
        Environment.Exit(0);
    }
}