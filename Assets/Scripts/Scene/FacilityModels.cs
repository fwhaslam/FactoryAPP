// Copyright (c) 2026 Frederick William Haslam born 1962 in the USA.
// Licensed under "The MIT License" https://opensource.org/license/mit/

using FactoryModel.Models.Enums;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using static FactoryModel.Models.Enums.BeltDisplayBaseEnum;
using static FactoryModel.Models.Enums.FacilityTypeEnum;

public class FacilityModels : MonoBehaviour {

    static internal Dictionary<FacilityTypeEnum,GameObject> FacilityMap = new Dictionary<FacilityTypeEnum,GameObject>();
    static internal Dictionary<BeltDisplayBaseEnum,GameObject> BeltMap = new Dictionary<BeltDisplayBaseEnum,GameObject>();

    public GameObject OffscreenHolder;

    // public values
    public GameObject OneInOutThruGO;
    public GameObject OneInOutBendGO;

    public GameObject OneInTwoOutTeeGO;
    public GameObject OneInTwoOutLeftGO;
    public GameObject OneInTwoOutRightGO;

    public GameObject OneInThreeOutGO;
    public GameObject TwoInOutThruGO;
    public GameObject TwoInOutBendGO;

    void Start() {
        Initialize();
    }

    /// <summary>
    /// Primary use.  Transform game 'types' into local models with textures.
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    static public GameObject GetTemplate( FacilityTypeEnum type ) {

        return null;
    }

    /// <summary>
    /// Create a map of FacilityTypeEnum to renderable templates.
    /// </summary>
    internal void Initialize() {

        // Belt Display Type Map
        BeltMap[ OneInOutThru ] = OneInOutThruGO;
        BeltMap[ OneInOutBend ] = OneInOutBendGO;
        BeltMap[ OneInTwoOutTee ] = OneInTwoOutTeeGO;
        BeltMap[ OneInTwoOutRight ] = OneInTwoOutLeftGO;
        BeltMap[ OneInTwoOutLeft ] = OneInTwoOutRightGO;
        BeltMap[ OneInThreeOut ] = OneInThreeOutGO;
        BeltMap[ TwoInOutThru ] = TwoInOutThruGO;
        BeltMap[ TwoInOutBend ] = TwoInOutBendGO;

        // default for non-belt facilities
        var defaultInfo = new BeltDisplayInfo(Empty,OneInOutThru,0,false);

        // Facility Detail Map
        var displayMap = BeltDisplayInfo.BeltDisplayMap;
        foreach ( FacilityTypeEnum type in Enum.GetValues(typeof(FacilityTypeEnum)) ) {

            var info = defaultInfo;
            if (displayMap.ContainsKey(type)) {
                info = displayMap[type];
            }

            // build display GO
            var index = FacilityMap.Count;
            var workGO = Instantiate( BeltMap[info.Base], OffscreenHolder.transform );
            FacilityMap[ type ] = workGO;
            workGO.name = type.ToString();
            workGO.transform.localPosition = new Vector3( index, 0f, 0f );
            workGO.transform.localRotation = Quaternion.Euler( 0f, 0f, 90f * info.Spin );

        }

    }
}
