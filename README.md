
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
A technical problem I encountered was that whenever the player kicked an item, the item would get instantly destroyed, without it being launched first. This was because the OnCollision enter method would instantly become true because it was still colliding with the ground. So, in order to solve this, I added a very short "buffer" time that restricted the destroy method from being ran until this very tiny buffertime ran out, then it would be able to destroy itself. After some testing, I found a sweetspot of about time.deltatime-0.02 that would let the item be launched, and destroyed the next time it hit a surface. This short amount of time even allowed me to destroy items that were basically touching a wall. 

## Playtesting Reports
### Milestone 1
#### Report 1

Partner: Thomas Fang (3d project)

Overall, You did a good job! Pretty much all of the criteria were met, except that the fact that there were no NPCs. I'm confused if this was intentional or not. But the houses worked well as an obstacle that ejected items. There were some bugs I noticed when playtesting. First, the walking animation does not play when the player walks backwards (S/Down Arrow). Also, I found a bug where I managed to clip the sphere underneath the terrain, and it was subsequently lost. I got a screenshot where I lost the ball when it clipped underneath the ground. <img width="1428" height="883" alt="image" src="https://github.com/user-attachments/assets/7fd9bb5c-8b10-49ef-a120-1834783c3e4e" />
As for the sphere thing, I don't know how it happened, i tried to replicate it, but it's inconsistent

#### Report 2

Partner: "Muphone" (2d Project) 

Hello! I just finished my playtest and I'd like to give my two cents on it. Firstly, you got everything on the criteria, but there are some bugs and oversights i noticed when playing. Firstly, the player does not have the ability to jump when they're standing on a kickable object. Secondly, this is more of a nitpick, but the level design is a little clutterly. Also, the borders at the top right and left have a hole in them, making it look weird. 

### Milestone 2
#### Report 1
Peer: Samuel Jia (2D Project)

Hello, the game seems good! you hit all the points in the rubric, though i think I do know how to get the "can't jump" bug. It's when the player is standing on a kickable object, probably because it doesn't count as the ground in your code. just a little addition in the code should resolve it!

#### Report 2
Peer: Ani M. (3D Project)

Hello, your build looks pretty good! there are a few parts you might want to bring your attention towards:

1. There is no Explosion SFX when items are ejected! That's a part of the rubric, so that's probably what you want to work on first!
2. It might just be a skill issue, but you can get the ball off of the platform border and it will fall into the void, without the ability to get it back
3. more of a nitpick, but the background music is really loud!

Other than those, you pretty much got every other part of the rubric, overall, you did a great job! 
There MIGHT be the explosion sfx but the music is too loud to hear anything else

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
