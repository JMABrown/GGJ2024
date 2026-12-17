using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class Main : MonoBehaviour
{
    public RawImage raw;
    public RectTransform FluidSimRect;
    
    public int N = 64;
    public float diff = 0.0f;
    public float visc = 0.0f;
    public float force = 5.0f;
    public float source = 100.0f;
    public float velDecay = 1.0f;
    
    public float forceScale;
    public float baseDensity = 0.2f;
    public float densityForceScale = 1.0f;
    
    public MeshFilter VirtualQuad;

    public float buttonPushForce = 10f;

    public GameObject ToyRoot;
    public GameObject ToyLButtonRoot;
    public GameObject ToyRButtonRoot;
    public float shakeDur;
    public float shakeStr;
    public int shakeVbr;
    public bool shakeFade;

    public float ButtonDur;
    public int ButtonVibr;
    public float ButtonElast;
    public Vector3 ButtonPunch;
    
    public float ButtonScaleDur;
    public int ButtonScaleVibr;
    public float ButtonScaleElast;
    public Vector3 ButtonScalePunch;

    private Texture2D _tex;
    private Color[] _colors;
    private Vector3 _pos0;
    private float[] _u, _u0, _v, _v0, _dens, _dens0;

    private List<FluidRigidBody> _fluidRigidBodies = new List<FluidRigidBody>();

    private static Main _instance;

    private void Awake()
    {
        _instance = this;
    }

    public static Main GetInstance()
    {
        if (_instance == null)
        {
            _instance = FindAnyObjectByType<Main>();
        }
        return _instance;
    }

    public void SubscribeFluidRigidBody(FluidRigidBody newRb)
    {
        _fluidRigidBodies.Add(newRb);
    }

    void Start()
    {
        if ((N & (N - 1)) != 0) Debug.LogError("定数Nは2の累乗にしてください");
        if (!raw) Debug.LogError("RawImageを指定してください");

        ClearData();
        
        _tex = new Texture2D(N, N, TextureFormat.RGB24, false);
        raw.color = Color.white;
        raw.texture = _tex;
        var newSprite = Sprite.Create(_tex, FluidSimRect.rect, FluidSimRect.pivot);
        var spriteContainer = new GameObject();
        spriteContainer.transform.parent = FluidSimRect;
        var sr = spriteContainer.AddComponent<SpriteRenderer>();
        sr.sprite = newSprite;
    }

    public static Vector3 WorldPointToGridSpace(Vector3 point, MeshFilter quadMesh, int GridSize)
    {
        var pointInLocalSpace = quadMesh.transform.InverseTransformPoint(point);
        var pointInGridSpace = new Vector3(GridSize*pointInLocalSpace.x + GridSize*0.5f,
            GridSize*pointInLocalSpace.y + GridSize*0.5f,
            GridSize*pointInLocalSpace.z);
        return Vector3.ProjectOnPlane(pointInGridSpace, quadMesh.mesh.normals[0]);
    }
    
    public static Vector3 GridPointToWorldSpace(Vector3 point, MeshFilter quadMesh, int GridSize)
    {
        var pointInLocalSpace = new Vector3((point.x - GridSize*0.5f)/GridSize,
            (point.y - GridSize*0.5f)/GridSize,
            point.z/GridSize);
        var pointInWorldSpace = quadMesh.transform.TransformPoint(pointInLocalSpace);
        return pointInWorldSpace;
    }

    public static int GetGridSize()
    {
        return _instance.N;
    }

    void Update()
    {
        float dt = Time.deltaTime * 10f;

        GetFromUI(_dens0, _u0, _v0);
        FluidMath.VelStep(N, ref _u, ref _v, ref _u0, ref _v0, visc, dt);
        FluidMath.DensStep(N, ref _dens, ref _dens0, ref _u, ref _v, diff, dt);
        FluidMath.DecayVel(N, ref _u, ref _v, velDecay);
        
        DrawDensity();
        
        foreach (var fluidRigidBody in _fluidRigidBodies)
        {
            foreach (var fluidSamplePoint in fluidRigidBody.SamplePoints)
            {
                int i, j, k;
                var fluidSampleGridPos = WorldPointToGridSpace(fluidSamplePoint.position, VirtualQuad, N);
                i = Mathf.CeilToInt(fluidSampleGridPos.x);
                j = Mathf.CeilToInt(fluidSampleGridPos.y);

                if (!(i < 0 || i >= N || j < 0 || j >= N))
                {

                    k = FluidMath.IX(N, i, j);

                    //var densityForce = baseDensity + _dens[k];
                    var densityForce = baseDensity + densityForceScale * _dens[k];
                    
                    //particleR2D.linearVelocity = new Vector2(_u[k] * densityForce * forceScale, _v[k] * densityForce * forceScale);
                    //fluidRigidBody.Rigidbody2D.AddForce(
                      //  new Vector2(_u[k] * densityForce * forceScale, _v[k] * densityForce * forceScale),
                      //  ForceMode2D.Force);
                    fluidRigidBody.Rigidbody2D.AddForceAtPosition(new Vector2(_u[k] * densityForce * forceScale, _v[k] * densityForce * forceScale),
                        fluidSamplePoint.transform.localPosition,
                        ForceMode2D.Force);
                }

                // apply bounds
                /*if (gridPos.x <= 1)
                {
                    particleR2D.linearVelocity = new Vector2(Mathf.Max(particleR2D.linearVelocity.x, 0f), particleR2D.linearVelocity.y);
                }
                if (gridPos.x >= N-1)
                {
                    particleR2D.linearVelocity = new Vector2(Mathf.Min(particleR2D.linearVelocity.x, 0f), particleR2D.linearVelocity.y);
                }
                if (gridPos.y <= 1)
                {
                    particleR2D.linearVelocity = new Vector2(particleR2D.linearVelocity.x, Mathf.Max(particleR2D.linearVelocity.y, 0f));
                }
                if (gridPos.y >= N-1)
                {
                    particleR2D.linearVelocity = new Vector2(particleR2D.linearVelocity.x, Mathf.Min(particleR2D.linearVelocity.y, 0f));
                }*/

                /*var minPos = GridToWorldSpace(new Vector2(1, 1));
                var maxPos = GridToWorldSpace(new Vector2(N-1, N-1));
                Debug.Log("ScreenToWorldPos x: " + GridToWorldSpace(gridPos).x + " y: " + GridToWorldSpace(gridPos).y);
                fluidRigidBody.transform.position = new Vector3(Mathf.Max(minPos.x, fluidRigidBody.transform.position.x),
                    Mathf.Max(minPos.y, fluidRigidBody.transform.position.y),
                    0);
                fluidRigidBody.transform.position = new Vector3(Mathf.Min(maxPos.x, fluidRigidBody.transform.position.x),
                    Mathf.Min(maxPos.y, fluidRigidBody.transform.position.y),
                    0);*/
            }
        }
    }

    /*Vector3 GridToWorldSpace(Vector2 v)
    {
        var vPrime = new Vector3(v.x - N * 0.5f, v.y - N * 0.5f, 1f);
        var local = raw.transform.TransformPoint(vPrime);
        var world = Camera.main.ScreenToWorldPoint(local);
        return world;
    }*/

    void ClearData()
    {
        int size = (N + 2) * (N + 2);

        _u = new float[size];
        _u0 = new float[size];
        _v = new float[size];
        _v0 = new float[size];
        _dens = new float[size];
        _dens0 = new float[size];
        _pos0 = Vector3.zero;
        _colors = new Color[N * N];

        for (int i = 0; i < size; i++)
        {
            _u[i] = _u0[i] = _v[i] = _v0[i] = _dens[i] = _dens0[i] = 0.0f;
        }
    }

    void GetFromUI(float[] d, float[] u, float[] v)
    {
        int i, j, k;
        int size = (N + 2) * (N + 2);

        for (i = 0; i < size; i++)
        {
            u[i] = v[i] = d[i] = 0;
        }

        if (Input.GetKeyDown("c")) ClearData();
        
        if (Input.GetKeyDown(KeyCode.J))
        {
            for (int s = 0; s < 10; s++)
            {
                //u[FluidMath.IX(N, s, 1)] = force;
                v[FluidMath.IX(N, s, 5)] = buttonPushForce;
            }

            d[FluidMath.IX(N, 3, 7)] = source;
            d[FluidMath.IX(N, 5, 7)] = source;
            d[FluidMath.IX(N, 7, 7)] = source;

            ToyRoot.transform.DOKill(true);
            ToyRoot.transform.DOShakeRotation(shakeDur, shakeStr, shakeVbr, fadeOut:shakeFade);

            ToyLButtonRoot.transform.DOKill(true);
            ToyLButtonRoot.transform.DOPunchPosition(ButtonPunch, ButtonDur, ButtonVibr, ButtonElast);
            ToyLButtonRoot.transform.DOPunchScale(ButtonScalePunch, ButtonScaleDur, ButtonScaleVibr, ButtonScaleElast);
        }
        
        if (Input.GetKeyDown(KeyCode.L))
        {
            for (int s = N - 10; s < N; s++)
            {
                //u[FluidMath.IX(N, s, 1)] = force;
                v[FluidMath.IX(N, s, 5)] = buttonPushForce;
            }
            
            d[FluidMath.IX(N, N - 3, 7)] = source;
            d[FluidMath.IX(N, N - 5, 7)] = source;
            d[FluidMath.IX(N, N - 7, 7)] = source;
            
            ToyRoot.transform.DOKill(true);
            ToyRoot.transform.DOShakeRotation(shakeDur, shakeStr, shakeVbr, fadeOut:shakeFade);
            
            ToyRButtonRoot.transform.DOKill(true);
            ToyRButtonRoot.transform.DOPunchPosition(ButtonPunch, ButtonDur, ButtonVibr, ButtonElast);
            ToyRButtonRoot.transform.DOPunchScale(ButtonScalePunch, ButtonScaleDur, ButtonScaleVibr, ButtonScaleElast);
        }

        if (!Input.GetMouseButton(0) && !Input.GetMouseButton(1)) return;

        Vector3 pos = raw.transform.InverseTransformPoint(Input.mousePosition);
        i = Mathf.CeilToInt(pos.x + N * 0.5f);
        j = Mathf.CeilToInt(pos.y + N * 0.5f);

        if (i < 0 || i >= N || j < 0 || j >= N) return;
        
        k = FluidMath.IX(N, i, j);

        // LEFT mouse click to push
        
        if (Input.GetMouseButton(0))
        {
            // Start of drag
            if (Input.GetMouseButtonDown(0))
            {
                _pos0 = pos;
                return;
            }

            u[k] = force * (pos.x - _pos0.x);
            v[k] = force * (pos.y - _pos0.y);
        }

        // RIGHT mouse click to place density
        if (Input.GetMouseButton(1))
        {
            d[k] = source;
        }

        // Reset start of drag
        _pos0 = pos;
    }

    void DrawDensity()
    {
        float d;

        for (int i = 0; i < N; i++)
        {
            for (int j = 0; j < N; j++)
            {
                d = _dens[FluidMath.IX(N, i + 1, j + 1)];
                _colors[i + N * j] = new Color(d, d, d);
            }
        }

        _tex.SetPixels(_colors);
        _tex.Apply();
    }
}