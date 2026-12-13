using System;
using UnityEngine;

public class FluidSim : MonoBehaviour
{
    public int StartingValueInput = 5;
    public float DiffusionInput = 1.0f;
    
    private const int X_DIM = 10;
    private const int Y_DIM = 10;
    private const int RELAX_STEPS = 20;
    private Vector2[,] velocityVectorField = new Vector2[X_DIM+2,Y_DIM+2];
    private Vector2[,] prevVelocityVectorField = new Vector2[X_DIM+2,Y_DIM+2];
    private float[,] densityField = new float[X_DIM+2,Y_DIM+2];
    private float[,] inputDensityField = new float[X_DIM+2,Y_DIM+2];
    private float[,] prev_densityField = new float[X_DIM+2,Y_DIM+2];
    private GameObject[,] visuals = new GameObject[X_DIM+2, X_DIM+2];
    
    private void Awake()
    {
        for (int i = 1; i < X_DIM; i++)
        {
            for (int j = 1; j < Y_DIM; j++)
            {
                visuals[i,j] = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                visuals[i, j].transform.localScale = new Vector3(1f, 1f, 1f);
                visuals[i, j].transform.localPosition = new Vector3(i, j, 0f);
                visuals[i, j].transform.parent = this.transform;
            }
        }

        inputDensityField[5, 5] = StartingValueInput;
    }

    private void Update()
    {
        Debug.DrawLine(new Vector3(0,0,0), new Vector3(1,1,1), Color.white);
        
        //VelocityStep ( X_DIM, Y_DIM, velocityVectorField, prevVelocityVectorField, 1.0f, Time.deltaTime);
        DensityStep ( X_DIM, Y_DIM, densityField, prev_densityField, velocityVectorField, DiffusionInput,Time.deltaTime);
        DrawDensity();
    }

    private Vector2[,] VelocityStep(int xDim, int yDim, Vector2[,] velVectorField, Vector2[,] prevVelVectorField, float viscosity, float dt)
    {
        return prevVelVectorField;
    }
    
    private float[,] DensityStep(int xDim, int yDim, float[,] densField, float[,] prevDensField, Vector2[,] velVectorField, float diffusion, float dt)
    {
        densField = AddSource(xDim, yDim, densField, inputDensityField, dt);
        densField = Diffuse ( xDim, yDim, 0, densField, prevDensField, diffusion, dt );
        //Advect ( xDim, yDim, 0, densField, prevDensField, velVectorField, dt );
        CopyValuesFromTo(densField, prevDensField);
        return densField;
    }
    
    float[,] AddSource ( int xDim, int yDim, float[,] vecField, float[,] inputField, float dt )
    {
        for (int i = 1; i < xDim; i++)
        {
            for (int j = 1; j < yDim; j++)
            {
                vecField[i,j] += dt*inputField[i,j];
            }
        }

        return vecField;
    }
    
    float[,] Diffuse( int xDim, int yDim, int boundsFlag, float[,] floatField, float[,] initialFloatField, float diff, float dt )
    {
        int i, j, k;
        float a=dt*diff*xDim*yDim;
        for ( k=0 ; k<RELAX_STEPS ; k++ ) {
            for ( i=1 ; i<=xDim ; i++ ) {
                for ( j=1 ; j<=yDim ; j++ ) {
                    floatField[i,j] = (initialFloatField[i,j] + a*(floatField[i-1,j] + floatField[i+1,j] + floatField[i,j-1] + floatField[i,j+1]))
                                    /(1.0f+4.0f*a);
                }
            }
            SetBounds( xDim, yDim, boundsFlag, floatField );
        }

        return floatField;
    }

    private Vector2[,] Advect(int numRows, int numCols, int boundsFlag, Vector2[,] d, Vector2[,] d0, Vector2[,] v, float dt)
    {
        int i0, j0, i1, j1;
        float x, y, s0, t0, s1, t1, dtx, dty;
        dtx = dt * numRows; // might need to swap these
        dty = dt * numCols;
        for (int i = 1; i <= numRows; i++)
        {
            for (int j = 1; j <= numCols; j++)
            {

                x = i - dtx * v[i, j].x;
                y = j - dty * v[i, j].y;

                if (x < 0.5f)
                {
                    x = 0.5f;
                }

                if (x > numRows + 0.5f)
                {
                    x = numRows + 0.5f;
                }

                i0 = (int)x;
                i1 = i0 + 1;

                if (y < 0.5f)
                {
                    y = 0.5f;
                }

                if (y > numCols + 0.5f)
                {
                    y = numCols + 0.5f;
                }

                j0 = (int)y;
                j1 = j0 + 1;

                s1 = x - i0;
                s0 = 1 - s1;
                t1 = y - j0;
                t0 = 1 - t1;
                d[i,j] = s0 * (t0 * d0[i0, j0] + t1 * d0[i0, j1]) + s1 * (t0 * d0[i1, j0] + t1 * d0[i1, j1]);
            }
        }
        
        SetBounds ( numRows, numCols, boundsFlag, d );

        return d;
    }
    
    Vector2[,] SetBounds (int xDim, int yDim, int b, Vector2[,] v)
    {
        // flag only seems to multiply those edges by -1 or not
        // but why is it on one row/col away from the edge?
        for ( int i=1 ; i<=xDim ; i++ ) {
            // bottom edge
            v[i, 0] = b == 2 ? -1.0f * v[i, 1] : v[i, 1];
            // top edge
            v[i, yDim + 1] = b == 2 ? -1.0f * v[i, yDim] : v[i, yDim];
        }
        
        for (int i = 1; i <= yDim; i++)
        {
            // left edge
            v[0, i] = b == 1 ? -1.0f * v[1, i] : v[1, i];
            // right edge
            v[xDim + 1, i] = b == 1 ? -1.0f * v[xDim, i] : v[xDim, i];
        }
        
        // corners
        /*v[0 ,0] = 0.5f*v[1,0] + 0.5f*v[0 ,1];
        v[0 ,maxY-1] = 0.5f*v[1,maxY-1] + 0.5f*v[0,maxY-2];
        v[maxX,0] = 0.5f*v[maxX-1,0] + 0.5f*v[maxX,1];
        v[maxX,maxY] = 0.5f*v[maxX,maxY-1]+0.5f*v[maxX-1,maxY-1];*/
        
        return v;
    }
    
    float[,] SetBounds (int xDim, int yDim, int b, float[,] v)
    {
        for ( int i=1 ; i<=xDim ; i++ ) {
            // bottom edge
            v[i, 0] = b == 2 ? -1.0f * v[i, 1] : v[i, 1];
            // top edge
            v[i, yDim + 1] = b == 2 ? -1.0f * v[i, yDim] : v[i, yDim];
        }
        
        for (int i = 1; i <= yDim; i++)
        {
            // left edge
            v[0, i] = b == 1 ? -1.0f * v[1, i] : v[1, i];
            // right edge
            v[xDim + 1, i] = b == 1 ? -1.0f * v[xDim, i] : v[xDim, i];
        }
        
        return v;
    }
    
    private float[,] CopyValuesFromTo(float[,] from, float[,] to)
    {
        for (int i = 1; i < X_DIM; i++)
        {
            for (int j = 1; j < Y_DIM; j++)
            {
                to[i, j] = from[i, j];
            }
        }
        return to;
    }

    private void DrawDensity()
    {
        for (int i = 1; i < X_DIM; i++)
        {
            for (int j = 1; j < Y_DIM; j++)
            {
                var density = densityField[i+1, j+1];
                visuals[i, j].transform.localScale = new Vector3(density, density, density);
            }
        }
    }
}
