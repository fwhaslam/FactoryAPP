// Copyright (c) 2026 Frederick William Haslam born 1962 in the USA.
// Licensed under "The MIT License" https://opensource.org/license/mit/

using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

using static Scripts.Models.MissionGlobals;

using FactoryModel.Builder;
using FactoryModel.Models;

using static FactoryModel.Models.Constants.SiteType;

namespace Scripts.Models {

    public class EventSiteModels : MonoBehaviour {

        public GameObject MakeEventGO;
        public GameObject VendEventGO;
        public GameObject EventSpoutGO;
        public GameObject EventSinkGO;

        // Start is called before the first frame update
        public void Awake() {
            Initialize();
        }

        internal void Initialize() {
            MissionGlobals.RegisterTemplateForSiteType( MakeEventCore, MakeEventGO );
            MissionGlobals.RegisterTemplateForSiteType( VendEventCore, VendEventGO );
            MissionGlobals.RegisterTemplateForSiteType( EventSpout, EventSpoutGO );
            MissionGlobals.RegisterTemplateForSiteType( EventSink, EventSinkGO );
        }
    }

}