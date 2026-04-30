# Learning-Journal-25-26
programming

14/10/25 week 2
if i create a repository in github and dont add a readme file i wont have anything to see on the repository page. fix this i have to click on the the example readme file and this will allow me to edit 
Process: I started by building the UI. I had to link C# functions (PlayGame and QuitGame) to Unity’s Button component.

The Difficulty: The Dead Button
The Struggle: At first, I clicked the buttons and... nothing. The code looked perfect, but the console was silent.

The Lesson: I learned about the EventSystem. I had accidentally deleted it while cleaning up the Canvas. Without an EventSystem, Unity doesn't know you're clicking on the screen.

The Fix: I re-added the UI EventSystem and realized that code is only half the battle; Unity’s hierarchy must be set up to listen to that code.


Movement & Input Friction
Process: Implementing WASD movement using Input.GetAxis and Rigidbody.AddForce.

The Difficulty: The Silent Keyboard
The Struggle: I wrote the code to move the cube, but when I pressed 'W', the cube just sat there. I thought my code was "broken."

The Lesson: I discovered that Unity’s Input Manager names have to match the code exactly. I had a typo in my string ("Horizontal" vs "horizontal"). Also, I realized that if the moveSpeed value is too low, the physics engine won't overcome the friction of the floor.

The Fix: I went into Project Settings > Input Manager, verified the names, and boosted the force values. I also learned to use Debug.Log to check if my keys were actually registering in the background.

The Coin Collection 
Process: Writing a script to Destroy a coin object when the Player (Cube) touches it.

The Difficulty: The Solid Wall Effect
The Struggle: Instead of collecting the coin, my cube just kept bumping into it like it was a brick wall. The coin wouldn't disappear.

The Lesson: This was a multi-step fail.

I forgot to check Is Trigger on the coin's collider.

My code was looking for a Tag called "Player", but I hadn't actually assigned that tag to my Cube in the Inspector.

The Fix: I learned that in Unity, Collisions are a handshake. If one hand is missing (the Tag) or the other hand is closed (the Trigger checkbox), the "handshake" (the code) never happens.
