// Copyright (c) 2026 Frederick William Haslam born 1962 in the USA.
// Licensed under "The MIT License" https://opensource.org/license/mit/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Scripts.Tools;
using Scripts.Models;
using Scripts.UI;

using FactoryModel.Builder;
using FactoryModel.Models;

using static FactoryModel.Models.Enums.FacilityTypeEnum;
using static FactoryModel.Models.Enums.TileTypeEnum;

/// <summary>
/// Freeze the camera, take point input to drop facilities onto tiles.
/// </summary>
public class EditTerrainMode : MonoBehaviour {

    // public values
    public GameObject trackPanel;
    public GameObject worldMesh;
    public GameObject facilityLibrary;

    // world display objects
    internal GameObject drawPlanGO;
    internal Transform drawPlanTFM;
    internal Dictionary<Where, GameObject> trackPlanGOs;

    // game model
    internal bool isEditMode;
    internal static TerrainManager Mgr;

    // user interface
    internal GameObject startTrackingPanel,finishTrackingPanel;
    internal bool isDragging;

    // last entries to 'debounce' the world action
    internal Where lastLoc;

    // Start is called before the first frame update
    void Start() {
        
        isEditMode = false;

        startTrackingPanel = trackPanel.transform.Find( "StartTracking").gameObject;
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
        
        Mgr = MissionGlobals.Mgr;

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

        startTrackingPanel.SetActive( !enterMode );
        finishTrackingPanel.SetActive( enterMode );

        //drawPlanMap.Clear();
        isDragging = false;
        lastLoc = Where.NOWHERE;
        trackPlanGOs.Clear();

        CameraHandler.blockInputRequest.Invoke( enterMode );
    }

    public void EnactEdit() {

        Mgr.ApplyChange();
        ClearDrawing();

        // release camera - switch buttons
        SetEditMode(false);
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
print("LOC="+loc.ToDisplay()+"   LAST="+lastLoc.ToDisplay());
        lastLoc = loc;

        List<Where> changed = null;
        if (Mgr.ContainsKey(loc)) {
            changed = Mgr.RemoveFromPlan(loc);
        }
        else {
            changed = Mgr.SubmitToPlan( loc, BeltN2S );
        }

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

    internal void DrawPlan( List<Where> changed, FacilityPlan plan ) {

        var list = new List<Where>();

        // removed changed tiles :: add one model for each tile
        foreach ( var loc in changed ) {

            var planTile = plan[loc];
            var baseTile = Mgr.Map.Get(loc);

            // remove existing model
            if (trackPlanGOs.ContainsKey(loc)) { 
                var removeGO = trackPlanGOs[loc];
                DestroyImmediate( removeGO );
            }

            // add new model
print("DrawPlan Facility="+planTile.Facility);
            var workGO = FacilityModels.FacilityMap[ planTile.Facility ];
            var work = Instantiate( workGO, drawPlanTFM );

            var workTFM = work.transform;
            workTFM.name = WorldMesh.TileKey( planTile );
            workTFM.localScale = new Vector3( 1f, 1f, 1f );
            workTFM.localPosition = WorldMesh.FaciliityPosition( baseTile );

            trackPlanGOs[ loc ] = workTFM.gameObject;
        }

    }
}
