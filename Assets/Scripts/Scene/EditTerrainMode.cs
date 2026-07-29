// Copyright (c) 2026 Frederick William Haslam born 1962 in the USA.
// Licensed under "The MIT License" https://opensource.org/license/mit/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Scripts.Tools;
using Scripts.Models;
using Scripts.UI;

using static Scripts.Models.MissionGlobals;

using FactoryModel.Builder;
using FactoryModel.Models;

namespace Scripts.Scene {

    /// <summary>
    /// Freeze the camera, take point input to drop facilities onto tiles.
    /// </summary>
    public class EditTerrainMode : MonoBehaviour {

        // public values
        public GameObject trackPanel;
        public GameObject worldMesh;
        public GameObject facilityLibrary;
        public GameObject craftingMarkerGO;

        // world display objects
        internal GameObject drawPlanGO;
        internal Transform drawPlanTFM;
        internal Dictionary<Where, GameObject> trackPlanGOs;

        // game model
        internal bool isEditMode;
        //internal static BeltFacilityManager Mgr;

        // user interface
        internal GameObject editMenuPanel,finishTrackingPanel;
        internal bool isDragging;

        // last entries to 'debounce' the world action
        internal Where lastLoc;

        // Start is called before the first frame update
        void Start() {
        
            isEditMode = false;

            editMenuPanel = trackPanel.transform.Find( "EditMenu").gameObject;
            finishTrackingPanel = trackPanel.transform.Find( "FinishTracking").gameObject;

            drawPlanGO = new GameObject("DrawPlanGO");
            drawPlanTFM = drawPlanGO.transform;
            drawPlanTFM.parent = worldMesh.transform;
            trackPlanGOs = new();

        }

        // Update is called once per frame
        void Update() {
    //Debug.Log("UPDATING");
            if (isEditMode) { 
    //Debug.Log("EDITING");
                CheckForEditInput();
            }
        }

    //======================================================================================================================

        // Button Actions
        public void StartEdit() {
        
            //this.Mgr = MissionGlobals.Mgr;

            // debounce
            lastLoc = Where.NOWHERE;
 
            // freeze camera- switch buttons
            SetEditMode( true );
        }

        /// <summary>
        /// True to start tracking, False to finish.
        /// </summary>
        /// <param name="doStart"></param>
        internal void SetEditMode( bool enterMode ) {

            isEditMode = enterMode;

            editMenuPanel.SetActive( !enterMode );
            finishTrackingPanel.SetActive( enterMode );

            //drawPlanMap.Clear();
            isDragging = false;
            lastLoc = Where.NOWHERE;
            trackPlanGOs.Clear();

            CameraHandler.blockInputRequest.Invoke( enterMode );
        }

        public void EnactEdit() {

            var enactPlan = Mgr.Plan;
            var changeLocs = Mgr.ApplyChange();

            // remove gameobjects attached to the ConstructionPlan
            ClearDrawing();

            // release camera - switch buttons
            SetEditMode(false);

            // cleanup
            MissionGlobals.missionChange.Invoke( changeLocs );
        }

        public void CancelEdit() {

            Mgr.CancelChange();
            ClearDrawing();

            // release camera - switch buttons
            SetEditMode(false);
        }

    //======================================================================================================================

        internal void CheckForEditInput() {
        
            // Mouse 
            // IMPORTANT: unity touch-emulation means we MIGHT trigger both mouse+touch; adding returns to Touch Screen
		    if (Input.mousePresent) {

                if (Input.GetMouseButtonDown(0)) {
                    isDragging = true;
                }
                else if (Input.GetMouseButtonUp(0)) {
                    isDragging = false;
                }
            
                if (isDragging) {
                    Where worldLoc = MissionGlobals.ScreenToMapLoc( Input.mousePosition );
                    EditAtPosition( worldLoc );
                }

                return;
		    }

            // Touch
            // IMPORTANT: unity touch-emulation means we MIGHT trigger both mouse+touch; adding returns to Touch Screen
            if (Input.touchSupported && Input.touchCount==1) {

                var touch = Input.GetTouch(0);
                if ( ClickLayerHandler.IsTouchOverGUI(touch) || touch.phase==TouchPhase.Ended || touch.phase==TouchPhase.Canceled ) {
                    isDragging = false;
			    }
                else if ( touch.phase==TouchPhase.Began ) {
                    isDragging = true;
			    }

                if (isDragging) {
                    Where worldLoc = MissionGlobals.ScreenToMapLoc( touch.position );
                    EditAtPosition( worldLoc );
                }

                return;
		    }
	    }

        /// <summary>
        /// Edit the map at the specified position.
        /// </summary>
        /// <param name="loc"></param>
        internal void EditAtPosition( Where loc ) {

    //print("LOC="+loc.ToDisplay()+"   LAST="+lastLoc.ToDisplay());
            // debounce
            if ( lastLoc.Equals(loc) ) return;
    //print("NO MATCH !!!");
    //print("LOC="+loc.ToDisplay()+"   LAST="+lastLoc.ToDisplay());
            lastLoc = loc;

            List<Where> changed = Mgr.SubmitBeltToPlan( loc );

            // cleanup
            DrawPlan( changed, Mgr.Plan );
        }

//======================================================================================================================

        internal void ClearDrawing() {
            foreach ( var planGO in trackPlanGOs.Values ) {
                DestroyImmediate( planGO );
            }
            trackPlanGOs.Clear();
        }

        internal void DrawPlan( List<Where> changed, ConstructionPlan plan ) {

            var list = new List<Where>();

            // removed changed tiles :: add one model for each tile
            foreach ( var loc in changed ) {


                // remove existing model
                if (trackPlanGOs.ContainsKey(loc)) { 
                    var removeGO = trackPlanGOs[loc];
                    DestroyImmediate( removeGO );
                }

                var planTile = plan[loc];
                var planSite = planTile.Site;
                var baseTile = Mgr.Map.Get(loc);

                // add new model
//print("DrawPlan Facility="+planTile.Site);
                var workGO = MissionGlobals.SiteTypeGORegistry[ planTile.Site.Type ];
                var work = Instantiate( workGO, drawPlanTFM );

                var workTFM = work.transform;
                workTFM.name = DisplayMission.TileKey( planTile );
                workTFM.localScale = new Vector3( 1f, 1f, 1f );
                workTFM.localPosition = DisplayMission.SitePosition( baseTile, planSite );

                trackPlanGOs[ loc ] = workTFM.gameObject;

                // add crafting marker to new model
                var marker = Instantiate( craftingMarkerGO, workTFM );
            }

        }
    }

}