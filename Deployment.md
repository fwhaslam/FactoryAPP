Deployment.md
===========================

Notes on the deployment process.  I need to remember how I do certain things.


Modeling Scale
============================

The world uses 1 meter for one tile.  Each tile represents a much larger area,
but we stick to the 1 meter for tile to make modeling more consistent.

Terrain is generally just a color and an height.

'Events' are regions that produce or consume products.  Usually 2x2, and drawn to 
display contents more like 100 meters or more in size.

'Sites' are buildings which process products.  Various sizes, 1x1, 1x3, 3x3, etcetera.
They are drawn to display more like 30 meters per tile in size.

Models are meant to be simplistic and 'cartoony'.


Blender / Unity
============================

The blender files usually have multiple models in a single file to simplify reuse 
of model parts.

Each model is a single collection at its base.  
Most of the objects within the models use a single color material.

EXPORTING TO UNITY
------------------

Export as FBX with three changes to settings:
1. Path Mode > Copy ( will store materials and animations as part of destination file )
1. Limit To > Visible Objects ( only select the collection for the model )
1. Apply Scaling > FBX All  ( makes sure unity scale remains '1' instead of becoming '100' )

When using in Unity, models will be added to an offsceen library section.
Each model will have three layers.
1. 'ObjectName'View > library view, angled at X=75/Y=15
1. 'ObjectName'GO > object to be linked by code.  Has scripts, but no scaling, offset nor rotations
1. 'ObjectName' > the actual model.  Scaled to match game tiles, rotated so -Z is 'up'.

