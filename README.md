# Technical Artist Assignment – Unity (BattleBucks)

Stylized Arcade Car Runner – Dashy Crashy Inspired

--------------------------------------------------

PROJECT OVERVIEW

This project is a stylized endless runner built with a focus on visual clarity, responsive gameplay, and performance on low-end devices.

The base prototype (auto-forward movement + lane switching) was enhanced into a polished arcade experience by improving visuals, game feel, and system design.

--------------------------------------------------

ART DIRECTION

• Bright, high-key lighting  
• Stylized low-poly visuals (non-realistic)  
• Strong contrast and readability  
• Gameplay-driven visual feedback  

--------------------------------------------------

ENVIRONMENT

• Custom gradient sky (Sky / Equator / Ground)  
• Only sky color reacts during gameplay events  
• Stylized props for depth (trees, buildings)  
• Clean road composition for readability  

--------------------------------------------------

CAR & GAME FEEL

• Lane switching with tilt, bounce, and spin  
• Jump with squash & stretch and smooth arc  
• Landing bounce for weight  
• Edge feedback at lane limits  
• Start animation for presentation  

--------------------------------------------------

CAMERA

• Smooth follow with damping  
• Consistent framing  
• FOV kick for speed feedback  

--------------------------------------------------

GAMEPLAY SYSTEMS

• Game state flow (Menu → Playing → Game Over)  
• Distance and collectible tracking  

Traffic:
• Lane-based spawning with spacing checks  
• Dynamic speed variation  
• Lightweight AI behavior  

Collectibles:
• Pattern spawning (Line / Zig-zag / Arc)  
• Object pooling system  

--------------------------------------------------

PERFORMANCE & OPTIMIZATION

• Object pooling (traffic + collectibles)  
• Reduced runtime allocations  
• Throttled raycasts  
• Minimal physics usage  
• Mobile-friendly shaders  

Dynamic scaling:
• FPS monitoring  
• Adaptive render scale (URP)  
• Quality level adjustment  

--------------------------------------------------

PERFORMANCE NOTE

The project is designed with mobile constraints in mind, including adaptive scaling and optimized systems.

While full device-side testing was limited, the architecture supports stable performance on low-end hardware and can be further validated with profiling.

--------------------------------------------------

CONTROLS

• Swipe Left / Right → Lane change  
• Swipe Up → Jump  
• Swipe Down → Quick land  
• Double Tap → Speed boost  

--------------------------------------------------

TOOLS

• Unity (URP)  
• Custom shader (gradient sky)  
• TextMeshPro  
• Low-poly assets (adapted for consistency)
• Autodesk 3ds Max  
• Adobe Photoshop 

--------------------------------------------------

SCOPE & CONSTRAINTS

This assignment was completed alongside ongoing work, so focus was on delivering a polished core experience within limited time.

--------------------------------------------------

FUTURE IMPROVEMENTS

• Audio & SFX  
• Haptics  
• Additional VFX  
• Environment variation  
• UI polish  

--------------------------------------------------

FINAL NOTE

This project reflects a Technical Artist approach: balancing visuals, performance, and game feel within practical constraints.
