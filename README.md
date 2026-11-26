# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
I encountered several technical errors when it came to building this milestone.
However, one significant error I spent like 2 hours to solve is the one I'd like to talk about
I was configuring the Checklist of items. The one that would get a checkmark whenever you kicked it in the game.
This was espesically confusing for me, as for some reason, I could NEVER get the checklist to work properly.
It was changing the checkmarks, sometimes it wasn't, sometimes it was checking the wrong object (the one that didn't get kicked) it was all really confusing

what WORKED though, was when I went back into my code to touch up some things. I cleaned it up, I read the unity documentation and some online articles about how to use lists for UI elements
I found online that if you make an empty gameobject with JUST one object and the checkbox, Unity will automatically (as long as you set it up in the inspector correctly) make a new checklist with the right icon.
For my project, I had something called a "panel" which contained the Icon for a Lobster and the empty check mark. In the script's seralized fields, I put in the corresponding elements of this panel into the script, which was tied to the panel. 
Then, I parented that panel to my HUD in the hierachy and made the panel a Prefab and deleted it from the scene, so that it would ONLY be instantiated by the HUD script. 
Then, I simply set the parameters in the HUD script so that it generates the checklist with the panel prefab.

I also added a Vertical Layout Group componenet, something I found out from the Unity Documentation to configure my checklist as all of the elements overlapped each other.
I tuned it until I found a value that worked, and stuck with it. 

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
TODO.

#### Report 2
TODO.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)