using System.Collections.Generic;
using UnityEngine;

namespace ScheduleOne.Math;
public static class PathSmoothingUtility
{
    public class SmoothedPath
    {
        public const float MARGIN;
        public List<Vector3> vectorPath;
        public List<Bounds> segmentBounds;
        public void InitializePath();
    }

    private const float MinControlPointDistance;
    private const int BSplineDegree;
    private const int CacheDensity;
    private const float MaxPointsPerUnit;
    private const float MinimalMaxPointsPerUnit;
    private const float MaxSegmentCacheSize;
    private static readonly float SamplingPointsPerUnit;
    public static SmoothedPath CalculateSmoothedPath(List<Vector3> controlPoints, float maxCPDistance = 20f);
    private static void DrawPath(SmoothedPath path, Color col, float duration);
    private static List<Vector3> InsertIntermediatePoints(List<Vector3> points, float maxDistance);
    private static void AppendBSplineApproximation(List<Vector3> controlPoints, List<Vector3> output);
    private static Vector3 EvaluateBSpline(List<Vector3> controlPoints, float tf, Vector3[] deBoorPoints);
    private static int GetClampedKnotValue(int knotIndex, int nPlus1, int maxKnotValue);
    private static int CalculateCacheSize(float segmentLength);
    private static float CalculateSamplingPointsPerUnit();
}