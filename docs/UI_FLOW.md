# UI flow

Style: draft A, beach signpost (`docs/ui-drafts/A-beach-signpost.png`).
Status: **Built** = in the game with the signpost look. **Later** = needs a gameplay feature that does not exist yet; not shown in the game.
Screens are built by `Tools > Tiny Road Trip > Set Up Signpost UI` (`Assets/Editor/SignpostUISetup.cs`). Running it again discards manual layout edits to them.

## Map

```mermaid
flowchart TD
  Icon([App icon]) --> Splash
  Splash --> Menu[Main menu]
  Menu -->|Play| Run[Run + HUD]
  Menu -->|Night Drive| Night[Night Drive unlock popup]
  Menu -->|Garage| Garage
  Menu -->|Missions| Missions
  Menu -->|Gear| Settings
  Menu -->|Trophy| Trophies
  Menu -->|Podium| Leaderboard
  Menu -->|Share| Share[Phone share sheet]
  Menu -->|Back| Exit[Exit popup]
  Night -->|Unlocked| Run
  Exit -->|Leave| Closed([App closed])
  Exit -->|Stay| Menu
  Run -->|Pause, Back, app minimised| Pause
  Pause -->|Resume| Run
  Pause -->|Restart| Run
  Pause -->|Main menu| Leave[Leave run popup]
  Leave -->|Stay| Pause
  Leave -->|Leave| Menu
  Run -->|Crash| Over[Game over]
  Over -->|Revive, once| Run
  Over -->|Drive again| Run
  Over -->|Main menu| Menu
```

Garage, Missions, Settings, Trophies and Leaderboard return to the main menu with their X button or Android Back.

## Screens

| # | Screen | Opens from | Shows | Goes to | Status |
|---|---|---|---|---|---|
| 1 | Splash | App icon | Studio name (placeholder lettering) | Main menu, automatically | Built |
| 2 | Main menu | Splash, Pause, Game over | Title, Play board, best distance, coin balance, Settings and Sound stones (more boards and stones come with their features) | Everything below | Built |
| 3 | Settings | Gear stone | Music, sound effects, vibration, privacy policy, credits, version | Main menu | Built |
| 4 | Exit popup | Back on main menu | "Leaving already?" Stay / Leave | Main menu or app closed | Built |
| 5 | Run + HUD | Play | Distance, coins, pause button, active power-ups; swipe hint on first run | Pause, Game over | Built |
| 6 | Pause | Pause button, Back, app minimised | Resume, Restart, Main menu, sound toggle | Run, Leave run popup | Built |
| 7 | Leave run popup | Main menu button on Pause | "Leave this run?" Stay / Leave | Pause or Main menu | Built |
| 8 | Game over | Crash | Distance, best, coins, best combo, New best badge; Drive again, Main menu | Run, Main menu | Built |
| 9 | Garage | Garage board | Car skins, power-up upgrades, coin balance | Main menu | Later |
| 10 | Missions | Missions board | 3 active missions, progress, reward | Main menu | Later |
| 11 | Night Drive popup | Locked board | Price, coins owned, Unlock | Run at night, Main menu | Later |
| 12 | Trophies | Trophy stone | Achievements | Main menu | Later |
| 13 | Leaderboard | Podium stone | Google Play Games ranking | Main menu | Later |
| 14 | Share | Share stone | The phone's own share sheet | Main menu | Later |
| 15 | Revive offer | Game over, once per run | Pay coins or watch an ad to continue | Run, Game over | Later |
| 16 | Daily reward | First launch of the day | Streak and coins | Main menu | Later |

The sound stone toggles mute in place and opens no screen.

## Android Back

| Where | Does |
|---|---|
| Main menu | Exit popup |
| Any panel or popup | Closes it |
| Run | Pause |
| Pause | Resume |
| Game over | Main menu |

## Still open

- Privacy policy: the link in Settings stays hidden until `Privacy Policy Url` is filled in on the MainMenu component.
- Splash: replace `splash_logo.png` when there is a real studio logo.
