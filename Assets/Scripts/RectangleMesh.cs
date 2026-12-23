using UnityEngine;
using UnityEngine.UI;

public class RectangleMesh
{
	public void Add(VertexHelper vertexHelper, RectangleShape shape)
	{
		const int CornerCount = 4;
		const int VerticesPerCorner = 2;
		int firstVertex = vertexHelper.currentVertCount;
		for (int cornerIndex = 0; cornerIndex < CornerCount; cornerIndex++)
		{
			int cornerVertex = firstVertex + cornerIndex * VerticesPerCorner;
			int nextCornerVertex = firstVertex + (cornerIndex + 1) % CornerCount * VerticesPerCorner;
			AddCornerVertices(vertexHelper, shape, cornerIndex);
			vertexHelper.AddTriangle(cornerVertex, cornerVertex + 1, nextCornerVertex + 1);
			vertexHelper.AddTriangle(cornerVertex, nextCornerVertex + 1, nextCornerVertex);
		}

		vertexHelper.AddTriangle(firstVertex, firstVertex + 2, firstVertex + 4);
		vertexHelper.AddTriangle(firstVertex, firstVertex + 4, firstVertex + 6);
	}

	private void AddCornerVertices(VertexHelper vertexHelper, RectangleShape shape, int cornerIndex)
	{
		// The outer vertices are transparent to smooth the jagged edges.
		const float SmoothEdgeWidth = 1f;
		float horizontalSign = cornerIndex == 1 || cornerIndex == 2 ? 1f : -1f;
		float verticalSign = cornerIndex >= 2 ? 1f : -1f;
		Vector2 cornerSigns = new Vector2(horizontalSign, verticalSign);
		Vector2 corner = Vector2.Scale(cornerSigns, shape.size / 2f);
		Color edgeColor = shape.color;
		edgeColor.a = 0f;
		vertexHelper.AddVert(GetPosition(shape, corner), shape.color, Vector4.zero);
		vertexHelper.AddVert(GetPosition(shape, corner + cornerSigns * SmoothEdgeWidth), edgeColor, Vector4.zero);
	}

	private Vector2 GetPosition(RectangleShape shape, Vector2 offset)
	{
		float radians = shape.angleDegrees * Mathf.Deg2Rad;
		Vector2 rightAxis = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
		Vector2 upAxis = Vector2.Perpendicular(rightAxis);
		return shape.center + rightAxis * offset.x + upAxis * offset.y;
	}
}
