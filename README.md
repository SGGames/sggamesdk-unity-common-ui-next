# SGGameSDK Unity - Common UI Next (v6+)

![License](https://img.shields.io/badge/license-MIT-blue)

SGGameSDK for Unity is a collection of Unity frameworks & libraries that ease Unity game development. 

**Common UI Next** is a comprehensive UI component library designed for Unity 6.0+ that provides ready-to-use UI components, animations, and effects with minimal setup.

This is the next iteration of the original SGCommonUI library (for v2019, only for Built-in Render Pipeline), rebuilt to leverage Unity 6 features, PrimeTween for animations, and the new Unity Input System.

## 📋 Table of Contents

- [Compatibility](#compatibility)
- [Dependencies](#dependencies)
- [Features Overview](#features-overview)
- [UI Components](#ui-components)
- [Animation & Tween](#animation--tween)
- [Text Effects](#text-effects)
- [Transitions](#transitions)
- [Cursor System](#cursor-system)
- [Design Philosophy](#design-philosophy)
- [Installation](#installation)
- [Quick Start](#quick-start)
- [Documentation](#documentation)

## ✅ Compatibility

- **Unity Version:** 6.0+
- **Input System:** New Unity Input System
- **Animation:** PrimeTween (recommended)

## 📦 Dependencies

- **[PrimeTween](https://github.com/KyryloKuzyk/PrimeTween)** - High-performance animation library (optional but recommended)
- **Unity Input System** - For modern input handling

> **Note:** Components gracefully fall back to coroutine-based animations if PrimeTween is not installed.

## 🎯 Features Overview

### ✨ What's Included

- **15+ Ready-to-use UI Components**
- **12+ Text Effects** for dynamic typography
- **30+ Tween Presets** for smooth animations
- **10+ Transition Effects** for scene/UI transitions
- **Custom Cursor System**
- **Editor Integration** with custom inspectors
- **PrimeTween Integration** for optimal performance

---

## 🎨 UI Components

### Layout Components

#### **ColumnComponent**
Vertical layout component for stacking UI elements.
- Auto-spacing and alignment
- Dynamic child management

#### **RowComponent**
Horizontal layout component for side-by-side UI elements.
- Flexible spacing options
- Responsive sizing

#### **GridComponent**
Grid-based layout for organized content display.
- Customizable rows and columns
- Automatic child positioning

### Interactive Components

#### **AlertComponent**
Toast-style notifications with auto-hide functionality.
- **Features:**
  - Customizable display duration
  - Fade-out animation (with PrimeTween)
  - Auto-dismiss functionality
- **Methods:** `Show(string message)`, `Hide()`

#### **DialogComponent**
Modal dialog system for user interactions.
- **Features:**
  - Title and body text support
  - Close button integration
  - Fade animations
- **Methods:** `Show(string title, string body)`, `Hide()`

#### **NotificationPanel**
Advanced notification system with queuing.
- Notification stacking
- Priority system
- Auto-dismiss timers

#### **TabComponent** & **TabGroup**
Tab navigation system with content switching.
- **Features:**
  - Multi-tab support
  - Dynamic tab creation
  - Content area management
  - Visual feedback on selection

#### **TabItem**
Individual tab element with state management.

### Data Display Components

#### **CardComponent**
Card-style container for content presentation.
- Header, body, and footer sections
- Hover effects support
- Flexible content layout

#### **TableComponent** & **Table**
Data table with rows and columns.
- Dynamic data binding
- Sortable columns
- Cell formatting

#### **CarouselComponent**
Image/content carousel with smooth transitions.
- **Features:**
  - Snap-to-item functionality
  - Swipe/drag support
  - Index-based navigation
  - Configurable snap speed
- **Methods:** `SnapTo(int index)`

### Specialized Components

#### **NumberLabel**
Animated number counter with smooth transitions.
- **Features:**
  - Count-up/count-down animations
  - Format string support (decimals, currency, etc.)
  - PrimeTween integration for smooth easing
  - Play on awake option
- **Methods:** `PlayTo(float targetValue)`

#### **QuickText**
Enhanced text component with additional utilities.
- Text formatting helpers
- Dynamic text updates
- Style presets

---

## 🎬 Animation & Tween

### UITweenComponent

Powerful animation component with **30+ preset animations** and PrimeTween integration.

#### Animation Presets

**Basic Animations:**
- `MoveIn` - Slide element into view
- `MoveOut` - Slide element out of view
- `FadeIn` - Fade element in
- `FadeOut` - Fade element out

**Dynamic Effects:**
- `Giggle` - Quick subtle shake
- `Shake` - Shake effect
- `Jump` - Bounce up and down
- `Twist` - Rotation with return
- `Rotate` - Continuous rotation
- `PulseScale` - Scale pulse effect
- `Bounce` - Elastic bounce
- `Wobble` - Side-to-side wobble
- `Spin` - Full 360° rotation
- `Flash` - Opacity flash

**Advanced Effects:**
- `Pop` - Scale pop-in effect
- `Swing` - Pendulum swing
- `Flip` - 3D flip animation
- `Float` - Floating motion
- `Jiggle` - Rapid small movements
- `FlipScale` - Scale flip
- `RubberBand` - Elastic stretch
- `Skew` - Skew transformation
- `Stretch` - Scale stretch
- `Collapse` - Collapse animation
- `Expand` - Expand animation

#### Features
- **Directions:** Left, Right, Top, Bottom, Center, Custom
- **Easing:** Linear, OutCubic, InOutCubic, InQuad, OutQuad
- **Behaviors:** Loop, PingPong, Play on Awake, Delay Start
- **Customizable:** Duration, Distance, Amplitude, Frequency

#### Properties
```csharp
public float duration = 0.35f;
public Preset preset = Preset.FadeIn;
public Direction fromDirection = Direction.Left;
public Direction toDirection = Direction.Center;
public float moveDistance = 300f;
public bool loop = false;
public bool pingPong = false;
public bool playOnAwake = false;
public float delayStart = 0f;
public EaseType easeType = EaseType.Linear;
public float amplitude = 10f;
public float frequency = 6f;
```

### PrimeTweenAdapter

Integration layer for PrimeTween functionality.
- Seamless PrimeTween API access
- Fallback to coroutines when needed
- Performance optimizations

---

## 📝 Text Effects

### Character Animation Effects

#### **TypingEffect**
Typewriter-style text reveal animation.
- **Properties:**
  - `charInterval` - Time between characters
  - `playOnEnable` - Auto-start option
- **Methods:** `StartTyping()`

#### **FadeInLettersEffect**
Individual character fade-in animation.
- Sequential letter appearance
- Customizable fade timing

#### **SlideInEffect**
Characters slide into position.
- Directional slide options
- Staggered timing

### Dynamic Text Effects

#### **WaveEffect**
Sine wave vertical motion.
- **Properties:**
  - `amplitude` - Wave height
  - `frequency` - Wave speed

#### **ShakeEffect**
Random character position shake.
- Intensity control
- Continuous or triggered

#### **WobbleEffect**
Organic wobble motion.
- Natural-looking movement
- Configurable speed

#### **ScaleBounceEffect**
Character scale bounce animation.
- Bounce intensity
- Timing control

### Color & Style Effects

#### **BlinkEffect**
Blinking text effect.
- On/off cycling
- Customizable intervals

#### **ColorCycleEffect**
Cycle through color gradient.
- Multi-color support
- Smooth transitions

#### **LetterColorEffect**
Individual letter color control.
- Per-character coloring
- Rainbow effects

#### **GradientScrollEffect**
Scrolling gradient across text.
- Animated gradients
- Direction control

#### **OutlinePulseEffect**
Pulsing outline effect.
- Outline thickness animation
- Color pulsing

---

## 🔄 Transitions

### TransitionManager

Scene and UI transition system with **10+ transition types**.

#### Transition Types

- **Fade** - Standard fade in/out
- **SlideLeft** - Slide from/to left
- **SlideRight** - Slide from/to right
- **WipeHorizontal** - Horizontal wipe effect
- **WipeVertical** - Vertical wipe effect
- **ZoomIn** - Zoom in transition
- **ZoomOut** - Zoom out transition
- **CircleReveal** - Circular reveal/hide
- **NoiseDissolve** - Noise-based dissolve
- **Glitch** - Glitch effect transition

#### Usage
```csharp
TransitionManager tm = GetComponent<TransitionManager>();
tm.Play(TransitionType.Fade, duration: 0.6f, onComplete: () => {
    // Transition complete
});
```

---

## 🖱️ Cursor System

### CustomCursorComponent

Custom cursor system with state management.
- Multiple cursor states
- Hover effects
- Click feedback
- Hardware cursor replacement

---

## 🎯 Design Philosophy

The libraries follow these core principles:

✅ **Stay Close to Unity Standards**
- Works seamlessly with native Unity workflow
- No need to learn complex new systems

✅ **Small Learning Curve**
- Intuitive component design
- Clear naming conventions
- Well-documented APIs

✅ **Leverage Best Tools**
- PrimeTween for performance
- New Input System for modern input
- Unity 6 features

✅ **KISS (Keep It Simple, Stupid)**
- Straightforward implementations
- No over-engineering
- Easy to extend

✅ **Useful & Generic**
- Reusable across projects
- Flexible customization
- Production-ready

---

## 📥 Installation

### Via Unity Package Manager

1. Open **Package Manager** (`Window > Package Manager`)
2. Click `+` button → `Add package from git URL...`
3. Enter: `https://github.com/SGGames/sggamesdk-unity-common-ui-next.git`

### Via manifest.json

Add to your `Packages/manifest.json`:
```json
{
  "dependencies": {
    "com.sggame.common.ui.next": "https://github.com/SGGames/sggamesdk-unity-common-ui-next.git"
  }
}
```

---

## 🚀 Quick Start

### Example 1: Alert Notification
```csharp
using SGGame.CommonUINext;

AlertComponent alert = GetComponent<AlertComponent>();
alert.Show("Level Complete!");
```

### Example 2: Number Counter
```csharp
NumberLabel scoreLabel = GetComponent<NumberLabel>();
scoreLabel.PlayTo(1000f); // Animates from current to 1000
```

### Example 3: UI Tween Animation
```csharp
UITweenComponent tween = GetComponent<UITweenComponent>();
tween.preset = UITweenComponent.Preset.Pop;
tween.playOnAwake = true;
```

### Example 4: Scene Transition
```csharp
TransitionManager.Instance.Play(
    TransitionType.CircleReveal, 
    duration: 1f,
    onComplete: () => SceneManager.LoadScene("NextLevel")
);
```

---

## 📚 Documentation

For detailed documentation, see the [Documentation](./Documentation) folder.

### Useful Resources
- [Sample Scenes](./Samples/Scenes) - Working examples
- [Sample Scripts](./Samples/Scripts) - Code examples
- [How to Use Guide](./Samples/README_HowToUse.md) - Setup instructions

---

## 🤝 Contributing

Contributions are welcome! Please feel free to submit issues and pull requests.

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 🔗 See Also

- [SGGameSDK Documentation](https://www.sggame.us)
- [PrimeTween](https://github.com/KyryloKuzyk/PrimeTween)
- [Unity Input System](https://docs.unity3d.com/Packages/com.unity.inputsystem@latest)

---

**Made with ❤️ by SGGame**

For support: contact@sggame.us