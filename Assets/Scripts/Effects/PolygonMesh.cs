using UnityEngine;
using UnityEngine.UI;

public static class PolygonMesh
{
	public static void Add(VertexHelper vertexHelper, PolygonShape shape)
	{
		const int VerticesPerCorner = 2;
		int centerVertex = vertexHelper.currentVertCount;
		int cornerCount = shape.outline.Length;
		vertexHelper.AddVert(shape.center, shape.color, Vector4.zero);
		for (int cornerIndex = 0; cornerIndex < cornerCount; cornerIndex++)
		{
			int cornerVertex = centerVertex + 1 + cornerIndex * VerticesPerCorner;
			int nextCornerVertex = centerVertex + 1 + (cornerIndex + 1) % cornerCount * VerticesPerCorner;
			AddCornerVertices(vertexHelper, shape, cornerIndex);
			vertexHelper.AddTriangle(centerVertex, cornerVertex, nextCornerVertex);
			vertexHelper.AddTriangle(cornerVertex, cornerVertex + 1, nextCornerVertex + 1);
			vertexHelper.AddTriangle(cornerVertex, nextCornerVertex + 1, nextCornerVertex);
		}
	}

	private static void AddCornerVertices(VertexHelper vertexHelper, PolygonShape shape, int cornerIndex)
	{
		// The outer vertices are transparent to smooth the jagged edges.
		const float SmoothEdgeWidth = 1f;
		int cornerCount = shape.outline.Length;
		Vector2 previousCorner = GetCorner(shape, (cornerIndex + cornerCount - 1) % cornerCount);
		Vector2 corner = GetCorner(shape, cornerIndex);
		Vector2 nextCorner = GetCorner(shape, (cornerIndex + 1) % cornerCount);
		Vector2 edgeOffset = GetOutwardOffset(corner - previousCorner, nextCorner - corner) * SmoothEdgeWidth;
		Color edgeColor = shape.color;
		edgeColor.a = 0f;
		vertexHelper.AddVert(GetPosition(shape, corner), shape.color, Vector4.zero);
		vertexHelper.AddVert(GetPosition(shape, corner + edgeOffset), edgeColor, Vector4.zero);
	}

	private static Vector2 GetCorner(PolygonShape shape, int cornerIndex)
	{
		return Vector2.Scale(shape.outline[cornerIndex], shape.size);
	}

	// Returns the corner offset that moves both of its sides outwards by 1.
	private static Vector2 GetOutwardOffset(Vector2 previousSide, Vector2 nextSide)
	{
		const float SmallestDivisor = 0.02f;
		Vector2 previousNormal = -Vector2.Perpendicular(previousSide).normalized;
		Vector2 nextNormal = -Vector2.Perpendicular(nextSide).normalized;
		float divisor = 1f + Vector2.Dot(previousNormal, nextNormal);
		return (previousNormal + nextNormal) / Mathf.Max(SmallestDivisor, divisor);
	}

	private static Vector2 GetPosition(PolygonShape shape, Vector2 offset)
	{
		float radians = shape.angleDegrees * Mathf.Deg2Rad;
		Vector2 rightAxis = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
		Vector2 upAxis = Vector2.Perpendicular(rightAxis);
		return shape.center + rightAxis * offset.x + upAxis * offset.y;
	}
}
