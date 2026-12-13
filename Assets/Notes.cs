/*
 *
 * Grid, which stores u, v, u_prev, v_prev, density, density_prev (at each 2D cell)
 *
 * The loop: Add forces -> diffuse -> move
 *
 * Adding a force: literally just add it to the grid
 *
 * Densities are shared between direct neighbours (not diagonals)
 *
 * a=dt*diff*num_cells
 * for each cell
 *  for 20 steps (this is described as an iterative relaxation method)
 *      next_state = prev_state_start_of_frame + a * (next_state[cell_left] + next_state[cell_right] + next_state[cell_down] + next_state[cell_up]) / (1 + 4*a)
 *
 *
 * Instead of moving the cell centers forward in
 * time through the velocity field shown in, we look for the particles which end up exactly at
 * the cell centers by tracing backwards in time from the cell centers
 *
 * ADVECTION
 * void advect ( int N, int b, float * d, float * d0, float * u, float * v, float dt )
 * {
 *  int i, j, i0, j0, i1, j1;
 *  float x, y, s0, t0, s1, t1, dt0;
 *  dt0 = dt*N;
 *   for ( i=1 ; i<=N ; i++ ) {
 *    for ( j=1 ; j<=N ; j++ ) {
 *
 *     NEW POS
 *     x = i-dt0*u[IX(i,j)];
 *     y = j-dt0*v[IX(i,j)];
 *
 *     BOUNDARY CHECKS
 *     if (x<0.5)
 *      x=0.5;
 *     if (x>N+0.5)
 *      x=N+ 0.5;
 * 
 *     i0=(int)x;
 *     i1=i0+ 1;
 * 
 *     if (y<0.5)
 *      y=0.5;
 *     if (y>N+0.5)
 *      y=N+ 0.5;
 *
 *     j0=(int)y;
 *     j1=j0+1;
 * 
 *     s1 = x-i0;
 *     s0 = 1-s1;
 *     t1 = y-j0;
 *     t0 = 1-t1;
 *     d[IX(i,j)] = s0*(t0*d0[IX(i0,j0)]+t1*d0[IX(i0,j1)])+s1*(t0*d0[IX(i1,j0)]+t1*d 0[IX(i1,j1)]);
 * 
**/