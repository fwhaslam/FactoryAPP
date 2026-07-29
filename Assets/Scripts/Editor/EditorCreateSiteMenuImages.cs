// Copyright (c) 2023 Frederick William Haslam born 1962 in the USA.
// Licensed under "The MIT License" https://opensource.org/license/mit/

using UnityEditor;
using UnityEngine;

using System.IO;
using System.IO.Compression;
using UnityEditor.SceneManagement;
using System;
using System.Collections.Generic;


public class EditorCreateSiteImages {

    // in Scene hierarchy
    internal static string CAMERA_PATH = "/Offscreen/SiteRow/_Cameras";

    // in Assets folder
    internal static string IMAGE_FOLDER = "Assets/Art/Menu/";

    internal static void Jot(string msg){
        //Trace.WriteLine(msg);
        //Console.WriteLine(msg);
        //MonoBehaviour.print(msg);
        Debug.Log(msg);
    }

    [MenuItem("Tools/FactoryAPP: Build Site Images", priority=1)]
    internal static void BuildSiteImages() {

        Jot("BuildSiteImages - start");

        var worker = new EditorCreateSiteImages();
        worker.Build();

        Jot("BuildSiteImages - done");
    }

    internal void  Build() {
            
        //var cams = FindCameras( "/Offscreen" );
            
        var cams = FindCameras( "/Offscreen/SiteRow/_Cameras" );

        foreach (var cam in cams ) {
            BuildImage( cam );
        }
    }


    internal List<GameObject> FindCameras( string path ) {

        Jot("Looking for cameras at: "+path );
        var folder = GameObject.Find(path);

        if (folder==null) {
            throw new SystemException("Failed to find object at path");
        }

        Jot("Found="+folder.name);

        var list = new List<GameObject>();
        foreach(Transform child in folder.transform) {
            list.Add( child.gameObject );
        }
        return list;
    }

    internal void BuildImage( GameObject camGO ) {

        Jot("Cam="+camGO.name);
        var previousRT = RenderTexture.active;

        var trim = camGO.name;
        var imageName = trim.Substring(0,trim.Length-3);    // remove 'CAM' from end

        Jot("Image="+imageName);

        // prepare image buffer
        var cam = camGO.GetComponent<Camera>();
        var rt = new RenderTexture(320, 320, 24);
        cam.targetTexture = rt;

        // render
        RenderTexture.active = rt;
        cam.Render();
//        EditorUtility.SetDirty( rt ); // maybe need?

        // extract texture
        var tex2D = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
        tex2D.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);

        // store texture as PNG file
        var imagePath = IMAGE_FOLDER +imageName+".png";
        File.WriteAllBytes( imagePath, tex2D.EncodeToPNG());
        AssetDatabase.Refresh();

        // cleanup
        RenderTexture.active = previousRT;
        Jot("Saved Image="+imagePath);
   }

}