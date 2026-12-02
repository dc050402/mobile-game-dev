Optimising performance became an important part of development as the game was primarily designed for Android devices. Using my personal Samsung Galaxy A05s as my main testing device allowed me to test the game's performance on actual hardware rather than relying entirely on the Unity Editor.

During testing, I encountered a few performance issues. To begin with, the game was capped at 30 FPS on my phone and had unstable frame times. While investigating this, I discovered that my ground generation system was creating many small objects. To improve performance, I used object pooling by breaking the ground into 12 reusable sections. This gave the game a decent performance boost of around 15 FPS, bringing it to approximately 40–45 FPS. However, my target was 60 FPS, so this was not enough.

To investigate further, I used Unity's Profiler and examined the rendering statistics. The GPU appeared to be reaching 100% utilisation, which I also noticed after accidentally opening the development console on my device. This suggested that rendering performance could be a bottleneck. I also looked at the number of draw calls, batches and triangles being rendered. The results showed approximately 48 draw calls, 48 batches and 2.1 thousand triangles. These numbers suggested that the game's geometry was relatively simple, so reducing the polygon count was unlikely to make a significant difference by itself.

To improve performance further, I discovered that removing the Directional Light that was already in the scene and turning off post-processing through the main camera settings helped improve performance. After applying these changes, I ran the game again and checked the results using Unity's Profiler. The frame time was now much more consistent and closer to the 16.67 ms target.

After making and testing these changes, I was able to achieve 60 FPS on the Samsung Galaxy A05s. This brought the frame time down from approximately 24 ms to around 16.67 ms. Reaching this target was important because it showed that the game could run more smoothly on the intended hardware without significantly reducing its visual quality.

This process taught me the importance of profiling and testing on the actual target device. Initially, I was considering changing individual sprites and gameplay systems without knowing what was causing the slowdown. Using the Profiler gave me more useful information and helped me make decisions based on actual results rather than assumptions.

Profiler before Fixes:

Unity Profiler after Performance Fixes:

![[Pasted image 20261202020230.png]]