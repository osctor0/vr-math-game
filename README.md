# Oscar Torstensson

![headshot](https://user-images.githubusercontent.com/56030411/188513789-df9cc22b-130f-4136-9a22-0b35092ed25f.jpg)

# Description
I started off with thinking about my idea for the game. I came up with an idea where I would do a math game where you need the objects you will search for for doing the input to answer the math question. I figured a board would work well, so I started of designing that. I built a script (InstructionsChanger) where I keep track of which objects are at which numbers, and by doing that I can make it imbossible to cheat, at least everyway I can think of. I have functions in InstructionsChanger that are called from other scrips attached to the numbers, they are event driven and change the booleans in InstructionsChanger depending on if the right object is at the right place. After this I started implementing the teleporting, gripping and snapping functionality so that I could expand my world since my dorm-room is very limited in space. This code is based very heavily on what we build in class, however some modification had to be made which I discuss in issues. After the logic and movement was done and working i built the maze, then I added the reset functionality and also the sound functionality. When it comes to sound I figured that a button board that is spread out in the maze where you can get hints of where the objects are in form of sound would work well. 

# Issues

I ran into a few issues building this game. The first one was that after adding the snapping functionality the gripping functionality broke. You could still pull your selves around, however the translation vector was in the wrong space so the movement changed depending on how you where "snapped". We fixed this problem in class. Another problem was that you where able to teleport yourselves trough walls, I fixed this by changing the teleportation script. The script will now look at the tilt of the object where the Raycasts hit, and if they are not flat a boolean will change making the teleportation impossible trough walls. 




