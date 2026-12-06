
## 1. Introduction

Driftwake is a 2D endless runner developed in Unity for Android. It features player movement, jumping, sliding, obstacle spawning, collectibles, scoring and Zen Mode.

The aim was to create an enjoyable game with a relaxing, cosy and dreamlike atmosphere. This journal reflects on the main development decisions, technical challenges, testing, performance improvements and lessons I learned throughout the project.

## 2. Development Timeline and Key Decisions

### 2.1 Original Project Plan

The original concept was an endless runner aimed at players aged 18–25. I wanted to create something more relaxing than the intense style often associated with endless runner games.

The planned core mechanics were swiping, collecting and scoring. The initial scope included one playable level, three obstacle types and the main running, jumping and scoring systems.

I also established performance targets for the Samsung Galaxy A05s, including 60 FPS, memory usage below 500 MB, a cold start under two seconds and an APK size below 200 MB.

### 2.2 Changing from 3D to 2D

One of my biggest decisions was changing the game from 3D to 2D. I chose this because I felt it would speed up development, simplify debugging and improve performance on my relatively modest Android phone.

Working in 2D meant I could spend more time focusing on the core gameplay instead of managing a more complex 3D environment. I also expected there to be fewer interactions to account for when debugging.

Looking back, I think this was a sensible decision because it helped keep the project manageable. It also influenced my decision to use landscape orientation, which suited the final 2D gameplay better than the portrait orientation in my original plan.

### 2.3 Development Changes and Testing

During development, I created the main gameplay systems, including movement, jumping, sliding, ground generation, obstacle spawning and collectibles.

Testing revealed several issues, including small gaps between ground sections, obstacles spawning too close to pits and collisions pushing the player backwards. I adjusted ground positioning, improved obstacle spawning checks and changed collision behaviour to prevent the player from being pushed backwards.

I also increased the size and adjusted the position of the low sliding obstacle because players could jump over it too easily.

### 2.4 Zen Mode Design Decision

Zen Mode was planned from the beginning. I wanted it to give players a way to regain their footing if the normal gameplay became too intense.

Since Driftwake was intended to have a relaxing atmosphere, I felt it was important to offer something beyond continuous obstacle avoidance. Zen Mode allowed players to experience a calmer side of the game while supporting its overall identity.

Looking back, I think this helped distinguish Driftwake from a more traditional endless runner.

### 2.5 Player Feedback

Feedback from 10 participants helped identify problems I had not noticed during my own testing. These included the crystal hitbox being too square, obstacles spawning too close to gaps and situations where obstacle combinations made avoiding them practically impossible.

Players also discovered movement exploits. For example, the character could jump while falling into a hole or be pushed backwards and off-screen without triggering the game over state. These were unexpected situations that I had not considered when testing the game myself.

I used this feedback to adjust the crystal collider, improve obstacle spawning and fix the movement issues. I also changed the spawning logic to prevent combinations where players would need to jump over a gap and immediately slide underneath a block, or perform the reverse actions in quick succession.

These problems appeared to be resolved after the changes. This experience showed me that difficulty should come from requiring skill and quick reactions, rather than creating situations where players have no reasonable way to avoid an obstacle.

It also taught me the importance of testing with other people, as they can interact with a game in ways I might not anticipate.

## 3. Technical Challenges and Solutions

### 3.1 Object Pooling

One important performance improvement was implementing object pooling for the ground sections.

Originally, I repeatedly created and destroyed ground sections as the player progressed. However, the game was running poorly on my phone. While inspecting the Unity Hierarchy, I also realised that constantly creating and removing objects could be contributing to the problem.

I changed the system so that existing ground sections could be reused instead. I settled on 12 sections because this provided the best balance between performance and preventing visible gaps or pop-in as the player moved forward.

This taught me that reusing objects can be more efficient than constantly creating new ones, particularly when the same objects are needed throughout gameplay.

### 3.2 Random Obstacle Spawning

I chose random obstacle spawning because I wanted each playthrough to feel different. If obstacles appeared in the same order every time, players could eventually memorise the patterns, making the gameplay less challenging.

However, I learned that randomness needs to be controlled. During testing, obstacles sometimes spawned too close to pits, leaving players with very little time to react. I improved the spawning system by adding ground checks and configurable gap clearance.

I also addressed combinations of obstacles that required players to perform actions too quickly to avoid them. Looking back, I think random spawning was the right choice, but it taught me that variety should not come at the expense of fairness.

### 3.3 Zen Ripple Effect

I encountered a problem with the visual ripple effect used when activating Zen Mode. The original implementation disabled the entire GameObject when the effect was hidden, which prevented its coroutine from running correctly.

I changed the implementation to disable only the Image component rather than the entire GameObject. This allowed the script to remain active and play the animation when required.

This helped me understand the difference between disabling a component and deactivating a GameObject in Unity, particularly when coroutines are involved.

### 3.4 Android Audio Issues

During Android testing, background music and the Zen Mode sound did not play as expected, although sound effects such as jumping and collecting items worked.

Debugging logs suggested a missing AudioSource or music clip reference as a possible cause. This showed me that audio working in the Unity Editor does not guarantee that it will work correctly in an Android build.

The issue still required further verification, teaching me the importance of testing on the actual target device.

## 4. Performance Evaluation and Optimisation

Performance was important because Driftwake was developed for Android, with the Samsung Galaxy A05s used as the main testing device. My original target was 60 FPS, which has a theoretical frame-time budget of approximately 16.7 milliseconds.

### 4.1 Performance Improvements

The game initially ran at approximately 30 FPS on my phone. After implementing object pooling for the 12 ground sections, performance increased to around 45 FPS.

I then removed an unnecessary Directional Light and disabled post-processing effects. These features were not essential to the visual style I wanted, and removing them brought performance up to approximately 60 FPS, reaching the frame-rate cap I had set.

Importantly, these graphical changes made practically no noticeable difference to the game's appearance. This meant I could improve performance without compromising the visual experience. I learned that removing unnecessary features can sometimes be more effective than sacrificing parts of the intended presentation.

### 4.2 Performance Results and Limitations

I used the Unity Profiler to compare performance before and after optimisation. This allowed me to inspect CPU activity and see how the changes affected the game.

Although the observed FPS improvements were clear, I did not retain detailed measurements for every performance target. In particular, I cannot provide verified figures for memory usage, garbage collection allocations per frame or thermal behaviour. The 16.7 millisecond frame time is the theoretical budget for 60 FPS rather than a confirmed average measurement.

Looking back, I would keep more detailed Profiler records throughout development, including frame time, CPU usage, memory and garbage collection activity. This would make it easier to identify performance bottlenecks and provide stronger evidence of the improvements.

This taught me that optimisation should be supported by measurements rather than relying entirely on how smooth a game appears during testing.

## 5. AI-Assisted Coding

During development, I used ChatGPT to help with programming, debugging and understanding Unity features. I treated it as a tool to support my learning rather than something that would do the development for me.

My usual approach was to describe a problem, review the suggested solution and ask questions about why particular changes were necessary. I wanted to understand what the code did rather than simply copying something I could not explain.

For example, when working on the Zen Ripple Effect, I discussed why disabling the entire GameObject prevented the coroutine from working correctly. After understanding the explanation, I changed the implementation to disable only the Image component.

I also used this approach when improving obstacle spawning. I explored suggestions involving ground detection and gap clearance, then considered how they fitted into my existing systems.

I learned that AI-generated code is not always correct. It can misunderstand a project or suggest changes that are unsuitable for the existing implementation. Because of this, I needed to review suggestions and test changes in Unity. I remained responsible for deciding whether a solution was appropriate.

Overall, ChatGPT helped me work through problems while improving my understanding of C# and Unity. Its most valuable contribution was helping me understand why a solution worked, rather than simply providing code to copy.

## 6. Reflection and Lessons Learned

Developing Driftwake improved my understanding of Unity, C# programming and mobile game development. One of the biggest lessons was that getting features working is only part of development. Systems also need to be tested together to make sure they behave correctly.

Changing from 3D to 2D helped me keep the project manageable and focus on the intended gameplay experience. Implementing object pooling and removing unnecessary graphical features also gave me a better understanding of mobile performance optimisation.

Player testing was another important part of the project. It revealed problems with movement, obstacle placement and collisions that I had not discovered myself. It showed me that a game can work technically while still containing issues that affect how enjoyable or fair it feels.

If I continued developing Driftwake, I would focus on resolving the remaining camera shake issue after game over and verifying the Android audio problems. I would also keep more detailed performance records and test on the target device earlier and more regularly throughout development.

Overall, this project gave me practical experience in planning, programming, debugging and testing a mobile game. It improved my confidence when working with Unity and taught me to approach problems systematically, question suggested solutions and make decisions based on testing rather than assumptions.
### **7. Asset Acknowledgements**

| Asset                              | Creator   | Source                                                                                                                                                           |
| ---------------------------------- | --------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Starry Night - Parralax Background | Shiroze   | itch.io                                                                                                                                                          |
| Dummy 2D Character                 | Benvictus | itch.io                                                                                                                                                          |
| Hourglass Icon                     | IYIKON    | [Pngtree](https://pngtree.com/element/down?id=NDAxNzM1Mw==&type=1&time=1796575240&token=ZmJlMTljN2FlYjY4NzA2YzZjMTIxMDU2N2QxYzY4MzQ=&t=0&utm_source=chatgpt.com) |
| Pause Button Icon                  | Kharisma  | [Flaticon](https://www.flaticon.com/free-icons/pause-button?utm_source=chatgpt.com)                                                                              |


