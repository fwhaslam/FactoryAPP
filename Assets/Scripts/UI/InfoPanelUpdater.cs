// Copyright (c) 2026 Frederick William Haslam born 1962 in the USA.
// Licensed under "The MIT License" https://opensource.org/license/mit/

using System.Collections;
using System.Collections.Generic;
using System.Text;

using TMPro;
using UnityEngine;

using Scripts.Models;
using Scripts.Scene;

using FactoryModel.Models;
using FactoryModel.Models.Constants;

namespace Scripts.UI {

    public class InfoPanelUpdater : MonoBehaviour {

        //internal GameObject infoTMP;
        internal TMP_Text textTMP;

        // Start is called before the first frame update
        void Awake() {
            var infoTFM = transform.Find("InfoTMP");
            textTMP = infoTFM.GetComponent<TMP_Text>();
        }


        // Update is called once per frame
        void Update() {

            CheckForTileTouched();
        
        }


        internal void CheckForTileTouched() {
        
            // Mouse 
		    if (Input.mousePresent) {

                Vector2 peek = Input.mousePosition;
                //Vector3 worldPt = new( Screen.width/2f - peek.x, Screen.height/2f - peek.y, 1f );

                FixTileInfo( peek );
                return;
		    }

            // IMPORTANT: unity touch-emulation means we MIGHT trigger both mouse+touch; adding returns Touch Screen
            if (Input.touchSupported && Input.touchCount==1) {

                Touch touch = Input.GetTouch(0);
                Vector2 peek = touch.position;

                FixTileInfo( peek );
                return;
		    }
	    }

        internal void FixTileInfo( Vector2 screenPt ) {
//    print("SCREEN PT = "+screenPt);

            var loc = MissionGlobals.ScreenToMapLoc( screenPt );
            var newText = GetTileInfo( loc );

            textTMP.text = newText;
        }

        internal string GetTileInfo( Where loc ) {

            Tile tile = DisplayMission.Map.Get(loc);

            var buf = new StringBuilder();

            buf.Append("X/Y: "+loc.X+"/"+loc.Y);

            if (tile==null) {

                buf.Append("\nType: "+TileType.Sea);
                buf.Append("\nBuild: "+ SiteType.None );

            }

            else { 

                buf.Append("\nType: "+tile.Type);
                buf.Append("\nBuild: "+ tile.Site.Type );

                var plan = MissionGlobals.Mgr.Plan;
                if (plan.ContainsKey(loc)) {
                    Tile work = plan[loc];
                    buf.Append("\nPlan: "+work.Site.Type);
                }
            }

            return buf.ToString();
        }

        internal static string AsString( SiteType type ) {
            return nameof(type);
        }

    }

}