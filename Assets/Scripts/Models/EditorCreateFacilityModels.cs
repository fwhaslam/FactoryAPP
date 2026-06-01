// Copyright (c) 2026 Frederick William Haslam born 1962 in the USA.
// Licensed under "The MIT License" https://opensource.org/license/mit/

using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Scripts.Models {

    /// <summary>
    /// Intended for point by point creation of models.  Superceded by FacilityModels.
    /// </summary>
    public class EditorCreateFacilityModels : MonoBehaviour {

        public float Width = 0.7f;
        public float Depth = 0.15f;

        public Material material;

        internal enum FacilityLayout { 
            edge=0, 
            center=1
        }

        internal class CollectMesh {
            internal List<Vector3> Vertices { get; set; } = new();
            internal List<Vector3> Normals { get; set; } = new();
            internal List<int> Triangles { get; set; } = new();
            internal List<Vector2> UV { get; set; } = new();

            internal void AddQuad( FacilityLayout layout, Vector3 v0, Vector3 v1, Vector3 v2, Vector3 v3 ) {
            
                var normal = Vector3.Cross( v1 - v0, v2 - v0 );
                //var normal = Vector3.Cross( v2 - v0, v1 - v0 );

                // half of quad
                AddPoint( v0, normal, (layout==0?Vector2.zero:Vector2.zero) );
                AddPoint( v1, normal, (layout==0?Vector2.zero:Vector3.up) );
                AddPoint( v2, normal, (layout==0?Vector2.zero:Vector3.right) );
            
                // other half of quad
                AddPoint( v1, normal, (layout==0?Vector2.zero:Vector3.up) );
                AddPoint( v3, normal, (layout==0?Vector2.zero:Vector3.one) );
                AddPoint( v2, normal, (layout==0?Vector2.zero:Vector3.right) );
            }

            internal void AddPoint( Vector3 v, Vector3 n, Vector3 u ) {
                Triangles.Add( Vertices.Count );
                Vertices.Add(v);    Normals.Add(n);     UV.Add(u);
            }
        }

        // Start is called before the first frame update
        void Start() {

            //AddToLibrary( BuildSinglePathBelt() );
        }

        //void AddToLibrary( Transform workTFM ) {

        //    workTFM.SetParent( transform );
        //    workTFM.localPosition = new Vector3( 0f, 2f, 0f );

        //    var render = workTFM.AddComponent<MeshRenderer>();
        //    render.material = material;
        //}


        internal Transform BuildSinglePathBelt() {

            var name = "SinglePathBelt";
            var work = new GameObject(name);
            var workTFM = work.transform;

            var meshFilter = workTFM.AddComponent<MeshFilter>();
            var collect = new CollectMesh();

            // begin collecting points: top + bottom
            Vector3 v0, v1, v2, v3, v4, v5, v6, v7;
            collect.AddQuad(    
                FacilityLayout.center,
                v0=new Vector3(-0.5f, -Width/2f, -Depth), v1=new Vector3(-0.5f, +Width/2f, -Depth), 
                v2=new Vector3(+0.5f, -Width/2f, -Depth), v3=new Vector3(+0.5f, +Width/2f, -Depth) );
            collect.AddQuad(
                FacilityLayout.center,
                v4 = new Vector3(+0.5f, -Width / 2f, 0f), 
                v5 = new Vector3(+0.5f, +Width / 2f, 0f),
                v6 = new Vector3(-0.5f, -Width / 2f, 0f),
                v7 = new Vector3(-0.5f, +Width / 2f, 0f) );
            collect.AddQuad( FacilityLayout.center, v2, v3, v4, v5 );
            collect.AddQuad( FacilityLayout.center, v1, v0, v7, v6 );
            collect.AddQuad( FacilityLayout.edge, v3, v1, v5, v7 );
            collect.AddQuad( FacilityLayout.edge, v0, v2, v6, v4 );

            // mesh to object, return;
            meshFilter.sharedMesh = new Mesh(){
                name = name,
                vertices = collect.Vertices.ToArray(),
                normals = collect.Normals.ToArray(),
                uv = collect.UV.ToArray(),
                triangles = collect.Triangles.ToArray()
            };
            return workTFM;
        }

        
    //        startScale = transform.localScale;
        
    //        var meshFilter = transform.GetComponent<MeshFilter>();

    //        var blc = meshFilter.sharedMesh.vertices[0];
    //        var urc = meshFilter.sharedMesh.vertices[3];
    ////print("BLC="+blc);
    ////print("URC="+urc);

    //        meshFilter.sharedMesh = BuildMesh( blc, urc, meshFilter.name );

    //    }

    //    /// <summary>
    //    /// Assume the quad is 1x1
    //    /// </summary>
    //    /// <returns></returns>
    //    internal Mesh BuildMesh( Vector3 blc, Vector3 urc, string key ) {

    //        var dx = (urc.x-blc.x) / Cols;
    //        var dy = (urc.y-blc.y) / Rows;

    //        // points
    //        var vertices = new List<Vector3>();
    //        //var normals = new List<Vector3>();

    //        for ( int ix=0; ix<=Cols; ix++ ) {
    //            for ( int iy=0; iy<=Rows; iy++) {
    //                vertices.Add( new Vector3(  dx * ix + blc.x, dy * iy + blc.y, 0f ) );
    //                //normals.Add( Vector3.up );
    //            }
    //        }

    //        // triangles
    //        var triangles = new List<int>();

    //        for ( int ix=0; ix<Cols; ix++) {

    //            for ( int iy=0; iy<Rows; iy++) {

    //                var p1 = ix * (1+Rows) + iy;
    //                var p2 = p1 + 1;
    //                var p3 = p2 + Rows;
    //                var p4 = p3 + 1;

    //                // first triangle
    //                triangles.Add( p1 );
    //                triangles.Add( p2 );
    //                triangles.Add( p3 );

    //                // second triangle
    //                triangles.Add( p3 );
    //                triangles.Add( p2 );
    //                triangles.Add( p4 );

    //            }

    //        }

    //        // cleanup
    ////print("Vertices = " + string.Join( ",", vertices) );
    ////print("Triangles = " + string.Join( ",", triangles) );

    //        return new Mesh(){ 
    //            name = key,
    //            vertices = vertices.ToArray(),
    //            //normals = normals.ToArray(),
    //            triangles = triangles.ToArray()
    //        };
    //    }
    }

}