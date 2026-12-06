# Zen Run - QA Evidence Pack

**Platform:** Android  
**Game Engine:** Unity  
**Test Device:** Samsung Galaxy A05s (SM-A057G)  
**Build Version:** 1.0.0  
**Testing Date:** 04/12/2026

---

## 1. Introduction

This document records the testing and quality assurance carried out during the development of Zen Run.

Testing focused on Android compatibility, gameplay functionality, performance and player feedback.

## 2. Test Environment

|Item|Details|
|---|---|
|Game|Zen Run|
|Platform|Android|
|Device|Samsung Galaxy A05s|
|Device Model|SM-A057G|
|Game Engine|Unity|
|Target Frame Rate|60 FPS|
|Orientation|Landscape|
|Build Type|Android APK|
|Internet|Offline|

## 3. Test Plan and Results

The following tests were performed on the target Android device.

|Test|Procedure|Expected Result|Actual Result|
|---|---|---|---|
|Installation|Install APK|Game installs successfully|Pass|
|Cold Start|Close and reopen game|Game launches correctly|Pass|
|Warm Start|Background and reopen game|Game resumes correctly|Pass|
|Resume/Background|Minimise during gameplay|Game resumes without crashing|Pass|
|Incoming Call|Receive and end a call|Game handles interruption|Not tested|
|No Network|Disable Wi-Fi and mobile data|Game remains playable|Pass|
|Rotation|Attempt to rotate device|Game stays in landscape|Pass|
|Gameplay|Test jumping and sliding|Controls work correctly|Pass|
|Collectibles|Collect normal and gold orbs|Collectibles work correctly|Pass|
|Zen Mode|Activate Zen Mode|Slow-motion and visual effects work|Pass|
|Pause Menu|Pause and resume|Game returns to gameplay correctly|Pass|
|Game Over|Collide with an obstacle|Game over screen appears correctly|Fail: Camera shake continues indefinitely|

## 4. Performance Evaluation

Performance was tested on the Samsung Galaxy A05s.

### 4.1 Performance Measurements

|Metric|Recorded Result|
|---|---|
|Device|Samsung Galaxy A05s|
|Target Frame Rate|60 FPS|
|Observed Frame Rate|Approximately 60 FPS|
|Average Frame Time|Not formally measured|
|Test Duration|5 minutes|

At 60 FPS, the theoretical frame time is approximately 16.67 ms.

### 4.2 Performance Improvements

Several changes were made to improve performance:
**Object Pooling** - Pooled 12 ground sections to reduce repeated object creation and destruction.
**Lighting** -Removed the unnecessary Directional Light.
**Post-processing** - Disabled post-processing effects to reduce graphical overhead.
**Frame Rate** -  Set the application target frame rate to 60 FPS.

## 5. Bug Register

|Bug|Severity|Resolution / Status|
|---|---|---|
|Repeated ground creation caused performance overhead|Medium|Implemented pooling for 12 ground sections|
|Unnecessary lighting and post-processing|Medium|Removed Directional Light and disabled post-processing|
|Zen ripple coroutine error|Medium|Disabled the Image component instead of the entire GameObject|
|Obstacles spawning too close to pits|High|Added ground checks and gap clearance|
|Low obstacle positioned too close to ground|Medium|Adjusted vertical spawn offset|
|Background music missing on Android|High|Missing AudioSource or music reference identified; final verification required|
|Player slides after resuming|Medium|Requires further verification|
|Camera shake continues after game over|Medium|Unresolved|

### 5.1 Important Bug Resolutions

**Obstacles near pits**

Additional ground checks were added around the obstacle spawning position to prevent obstacles appearing too close to gaps.

**Zen Ripple Effect**

The Image component was disabled instead of the entire GameObject, allowing the ripple coroutine to run correctly.

## 6. Known Issues and Workarounds

One issue remains unresolved following testing:

|Issue|Severity|Status|Workaround|
|---|---|---|---|
|Camera shake continues indefinitely after game over|Medium|Unresolved|No confirmed workaround|

This issue was identified during the Game Over test in Section 3.

## 7. Player Survey

A survey was completed by 10 participants to collect feedback about gameplay, controls, difficulty and visual presentation.

### 7.1 Survey Insights and Development Changes

|No.|Player Feedback|Development Change|
|---|---|---|
|1|FPS too high|Capped frame rate to 60 FPS|
|2|Small gaps in floor|Adjusted ground object positioning|
|3|Player pushed backwards by ground objects|Locked player's X-axis movement and adjusted collisions|
|4|Player could jump over low obstacles|Increased low obstacle scale and adjusted offset|
|5|Obstacles too close to pits|Improved obstacle spawning checks|
|6|Crystal hitboxes too large|Reduced crystal Box Collider size|
|7|Jumping felt too floaty|Adjusted jump force and gravity|
|8|Game positioned too low on screen|Moved the game world upwards|

### 7.2 Survey Analysis

Feedback from the 10 participants helped identify areas for improvement in Zen Run.

The main improvements focused on player movement, obstacle placement, collectibles, jumping and screen positioning. These changes were implemented to improve gameplay and the overall player experience.

### 7.3 Supporting Evidence

The survey questionnaire and responses from all 10 participants are included below as supporting evidence.

The survey findings are summarised in Section 7.1, with the corresponding development changes.

![[Pasted image 20261206155806.png]]

![[Pasted image 20261206155819.png]]
## 8. Conclusion

Quality assurance helped improve the stability, performance and gameplay of Zen Run.

Testing was carried out on the Samsung Galaxy A05s, with improvements made to object pooling, lighting, obstacle placement and gameplay mechanics.

One issue involving camera shake after game over remains unresolved and requires correction before the final release.