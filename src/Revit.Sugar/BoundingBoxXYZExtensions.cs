using Autodesk.Revit.DB;

namespace Revit.Sugar;

/// <summary>
/// Extension methods for <see cref="BoundingBoxXYZ"/>.
/// </summary>
public static class BoundingBoxXyzExtensions
{
    private const double DefaultTolerance = 1e-9;

    extension(BoundingBoxXYZ boundingBox)
    {
        /// <summary>
        /// Determines whether the world-aligned bounds of two bounding boxes overlap.
        /// Suitable as a broad-phase check before an exact geometry intersection.
        /// </summary>
        /// <param name="other">The bounding box to test against.</param>
        /// <param name="tolerance">
        /// The allowed gap between the boxes that still counts as an overlap (e.g. touching
        /// boundaries). Defaults to <c>1e-9</c>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the two boxes' world-space extents intersect (within
        /// <paramref name="tolerance"/>); otherwise <see langword="false"/>.
        /// </returns>
        public bool Overlaps(BoundingBoxXYZ other, double tolerance = DefaultTolerance)
        {
            boundingBox = Guard.ThrowIfNull(boundingBox, nameof(boundingBox));
            other = Guard.ThrowIfNull(other, nameof(other));

            if (boundingBox.Transform.IsIdentity && other.Transform.IsIdentity)
            {
                return !(boundingBox.Max.X < other.Min.X - tolerance
                    || other.Max.X < boundingBox.Min.X - tolerance
                    || boundingBox.Max.Y < other.Min.Y - tolerance
                    || other.Max.Y < boundingBox.Min.Y - tolerance
                    || boundingBox.Max.Z < other.Min.Z - tolerance
                    || other.Max.Z < boundingBox.Min.Z - tolerance);
            }

            GetWorldBoundsCore(boundingBox, out XYZ min, out XYZ max);
            GetWorldBoundsCore(other, out XYZ otherMin, out XYZ otherMax);

            return max.X >= otherMin.X - tolerance && min.X <= otherMax.X + tolerance
                && max.Y >= otherMin.Y - tolerance && min.Y <= otherMax.Y + tolerance
                && max.Z >= otherMin.Z - tolerance && min.Z <= otherMax.Z + tolerance;
        }

        /// <summary>
        /// Computes the axis-aligned world-space bounds of this bounding box, accounting for its
        /// possibly non-identity <see cref="BoundingBoxXYZ.Transform"/>.
        /// </summary>
        /// <param name="min">The resulting world-space minimum corner.</param>
        /// <param name="max">The resulting world-space maximum corner.</param>
        public void GetWorldBounds(out XYZ min, out XYZ max)
        {
            boundingBox = Guard.ThrowIfNull(boundingBox, nameof(boundingBox));
            GetWorldBoundsCore(boundingBox, out min, out max);
        }

        /// <summary>
        /// Returns a new axis-aligned bounding box that contains this box's world bounds transformed by
        /// <paramref name="transform"/>.
        /// </summary>
        /// <param name="transform">The transform to apply to the world-space bounds.</param>
        /// <returns>A new bounding box containing the transformed corners.</returns>
        public BoundingBoxXYZ Transformed(Transform transform)
        {
            boundingBox = Guard.ThrowIfNull(boundingBox, nameof(boundingBox));
            transform = Guard.ThrowIfNull(transform, nameof(transform));

            GetWorldBoundsCore(boundingBox, out XYZ sourceMin, out XYZ sourceMax);
            TransformCorners(sourceMin, sourceMax, transform, out XYZ min, out XYZ max);
            return new BoundingBoxXYZ { Min = min, Max = max };
        }
    }

    /// <summary>
    /// Computes the axis-aligned world-space min/max corners of <paramref name="boundingBox"/>,
    /// accounting for its (possibly non-identity) <see cref="BoundingBoxXYZ.Transform"/>
    /// by transforming all 8 local corners and taking their bounds.
    /// </summary>
    /// <param name="boundingBox">The bounding box whose world bounds are computed.</param>
    /// <param name="min">The resulting world-space minimum corner.</param>
    /// <param name="max">The resulting world-space maximum corner.</param>
    private static void GetWorldBoundsCore(BoundingBoxXYZ boundingBox, out XYZ min, out XYZ max)
    {
        if (boundingBox.Transform.IsIdentity)
        {
            min = boundingBox.Min;
            max = boundingBox.Max;
            return;
        }

        TransformCorners(boundingBox.Min, boundingBox.Max, boundingBox.Transform, out min, out max);
    }

    /// <summary>
    /// Transforms all 8 corners of the box defined by <paramref name="from"/> and <paramref name="to"/>
    /// and returns the axis-aligned bounds around the transformed corners.
    /// </summary>
    private static void TransformCorners(XYZ from, XYZ to, Transform transform, out XYZ min, out XYZ max)
    {
        double minX = double.PositiveInfinity;
        double minY = double.PositiveInfinity;
        double minZ = double.PositiveInfinity;
        double maxX = double.NegativeInfinity;
        double maxY = double.NegativeInfinity;
        double maxZ = double.NegativeInfinity;

        for (int index = 0; index < 8; index++)
        {
            var vertex = new XYZ(
                (index & 1) == 0 ? from.X : to.X,
                (index & 2) == 0 ? from.Y : to.Y,
                (index & 4) == 0 ? from.Z : to.Z);
            XYZ transformedVertex = transform.OfPoint(vertex);

            minX = Math.Min(minX, transformedVertex.X);
            minY = Math.Min(minY, transformedVertex.Y);
            minZ = Math.Min(minZ, transformedVertex.Z);
            maxX = Math.Max(maxX, transformedVertex.X);
            maxY = Math.Max(maxY, transformedVertex.Y);
            maxZ = Math.Max(maxZ, transformedVertex.Z);
        }

        min = new XYZ(minX, minY, minZ);
        max = new XYZ(maxX, maxY, maxZ);
    }
}
