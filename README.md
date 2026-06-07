# Midwife Clinic Simulator

A Unity FPS/TPS clinic simulation prototype built as a personal mobile game project. The player controls Begum, a midwife who manages patients, listens to complaints at the reception desk, routes them to the right clinical room, performs examinations or treatments, collects payments, and upgrades the clinic over time.

## Project Goal

This project is designed as a warm, playable clinic simulator with light tycoon progression. It focuses on patient flow, room-based diagnosis/treatment loops, character interaction, mobile-friendly controls, and a small narrative touch with Furkan visiting the clinic.

## Current Features

- FPS exploration with optional third-person character view.
- TPS-style dialogue camera during patient conversations.
- Patient queue and reception flow.
- Multiple patient case types, including examination, ultrasound, x-ray, vaccination, medication consultation, and birth support.
- Room routing system for examination, ultrasound, x-ray, treatment, vaccination, and delivery rooms.
- Timed procedures with visible patient progress indicators.
- Treatment/payment/discharge loop where recovered patients return to reception, pay, and leave the clinic.
- Clinic economy with money, upgrade hooks, furniture/machine progression, and staff growth direction.
- Begum and Furkan character model integration.
- Furkan visit interactions.
- Basic combat/patience system prototype for angry patients.
- Runtime-built demo clinic scene with walls, room labels, furniture, doors, lighting, and navigation support.
- Runtime NavMesh support for patient movement.
- iOS/mobile preparation helpers.

## Controls

- `W / A / S / D`: Move and turn.
- `Mouse`: Look around in FPS mode.
- `E`: Interact with patients, rooms, stations, and dialogue prompts.
- `G`: Toggle FPS / third-person view.
- `Y`: Punch.
- `T`: Kick.
- `1 / 2 / 3`: Prototype upgrade actions at the upgrade/reception area.

## Unity Setup

1. Open the Unity project folder:
   `urbantransit-recovery`
2. Use Unity `2022.3.50f1` or a compatible Unity 2022 LTS version.
3. Open the demo scene or generate it from:
   `Tools > Midwife Clinic > Create Demo Scene`
4. Press Play.

## Important Unity Notes

- The project uses runtime scene generation for the prototype clinic.
- Patient movement is designed to work with NavMesh.
- If patients ignore walls, rebuild/check the NavMesh after scene creation.
- Some imported character, furniture, and animation assets are local prototype assets and may need further cleanup before production use.

## Repository Structure

- `urbantransit-recovery/Assets`: Gameplay scripts, models, materials, prefabs, and editor tools.
- `urbantransit-recovery/ProjectSettings`: Unity project settings.
- `urbantransit-recovery/Packages`: Unity package manifest and lock file.
- `urbantransit-recovery/README.md`: Project-specific setup notes.
- `BEGUM_MIDWIFE_CLINIC_ROADMAP.md`: Development roadmap and feature plan.

## Development Status

Prototype / work in progress. The main gameplay loop is being built iteratively:

1. Patient enters clinic.
2. Patient explains complaint at reception.
3. Begum chooses the correct room/procedure.
4. Patient moves to the room and waits if needed.
5. Begum performs the examination or treatment.
6. Result and treatment path are resolved.
7. Patient pays and leaves.
8. Clinic income is used for upgrades.

## Target Platform

The final target is iPhone/iPad through direct local deployment from Unity/Xcode, not an App Store release at this stage.

