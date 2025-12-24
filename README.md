# BeeStation Haptic Feedback

A lightweight, drop-in haptic feedback solution for Unity.
Supports iOS Taptic Engine (via `UIImpactFeedbackGenerator`) and Android Vibration (Standard & Predefined Effects).

## Features
- **iOS:** Uses native `UIImpactFeedbackGenerator` for Light, Medium, Heavy, and Selection feedback.
- **Android:** Uses `VibrationEffect` (API 26+) and Predefined Effects (API 29+) for an experience close to iOS. Fallbacks for older devices included.
- **Easy API:** Single line call `HapticFeedback.Trigger(HapticFeedback.HapticType.Light)`.

## Installation

### via Unity Package Manager (Git URL)
1. Open Unity Package Manager.
2. Click the `+` icon -> "Add package from git URL...".
3. Enter your repository URL (e.g., `https://github.com/your-username/com.beestation.haptic.git`).

## Usage

1. Import the namespace:
   ```csharp
   using BeeStation.Haptic;
   ```

2. Trigger haptic feedback:
   ```csharp
   // Light impact (like a small collision)
   HapticFeedback.Trigger(HapticFeedback.HapticType.Light);

   // Medium impact (standard interaction)
   HapticFeedback.Trigger(HapticFeedback.HapticType.Medium);

   // Heavy impact
   HapticFeedback.Trigger(HapticFeedback.HapticType.Heavy);

   // Selection change (tick)
   HapticFeedback.Trigger(HapticFeedback.HapticType.Selection);
   ```

## Requirements
- Unity 2021.3 or later recommended.
- iOS 10.0+ (for Taptic Engine).
- Android API 26+ (for `VibrationEffect`), API 29+ recommended for best results.
