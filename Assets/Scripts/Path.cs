using System.Collections.Generic;
using UnityEngine;

public class Path : MonoBehaviour
{
	private Vector3[] waypoints0 = new Vector3[11]
	{
		new Vector3(4f, 5f, 0f),
		new Vector3(2.5f, 3.5f, 0f),
		new Vector3(1.25f, 2.288093f, 0f),
		new Vector3(-0.1772872f, 0.4653797f, 0f),
		new Vector3(-1.227839f, -1.287825f, 0f),
		new Vector3(-0.221609f, -3.047079f, 0f),
		new Vector3(1.094873f, -1.401654f, 0f),
		new Vector3(0.1551273f, 0.4210579f, 0f),
		new Vector3(-1.25f, 2.021114f, 0f),
		new Vector3(-2.5f, 3.5f, 0f),
		new Vector3(-4f, 5f, 0f)
	};

	private Vector3[] waypoints1 = new Vector3[8]
	{
		new Vector3(4f, 3f, 0f),
		new Vector3(2.5f, 2f, 0f),
		new Vector3(1f, 1f, 0f),
		new Vector3(0f, 0f, 0f),
		new Vector3(-1f, 1f, 0f),
		new Vector3(-1f, 2.5f, 0f),
		new Vector3(0f, 4f, 0f),
		new Vector3(1f, 3f, 0f)
	};

	private Vector3[] waypoints2 = new Vector3[6]
	{
		new Vector3(4f, 3f, 0f),
		new Vector3(2.5f, 2f, 0f),
		new Vector3(1f, 1f, 0f),
		new Vector3(-1f, 1f, 0f),
		new Vector3(-2.5f, 2f, 0f),
		new Vector3(-4f, 3f, 0f)
	};

	private Vector3[] waypoints3 = new Vector3[17]
	{
		new Vector3(4f, 5f, 0f),
		new Vector3(2.5f, 3.5f, 0f),
		new Vector3(0f, 1.5f, 0f),
		new Vector3(-1.5f, -1f, 0f),
		new Vector3(-0.5f, -4f, 0f),
		new Vector3(0.5f, -4f, 0f),
		new Vector3(1.5f, -1f, 0f),
		new Vector3(0f, 1.5f, 0f),
		new Vector3(-1.5f, 3.5f, 0f),
		new Vector3(0f, 4f, 0f),
		new Vector3(1.5f, 3.5f, 0f),
		new Vector3(2f, 2f, 0f),
		new Vector3(1.5f, -1f, 0f),
		new Vector3(-1.5f, -1f, 0f),
		new Vector3(-2f, 2f, 0f),
		new Vector3(0f, 4f, 0f),
		new Vector3(4f, 5f, 0f)
	};

	private Vector3[] waypoints4 = new Vector3[7]
	{
		new Vector3(3f, 3f, 0f),
		new Vector3(2f, 3f, 0f),
		new Vector3(1f, 2.5f, 0f),
		new Vector3(0f, 2f, 0f),
		new Vector3(-1f, 1.5f, 0f),
		new Vector3(-2f, 1f, 0f),
		new Vector3(-3f, 1f, 0f)
	};

	private Vector3[] waypoints5 = new Vector3[12]
	{
		new Vector3(4f, 5f, 0f),
		new Vector3(2.5f, 4f, 0f),
		new Vector3(1f, 2f, 0f),
		new Vector3(1.5f, 0f, 0f),
		new Vector3(2f, -2f, 0f),
		new Vector3(1f, -4f, 0f),
		new Vector3(-1f, -4f, 0f),
		new Vector3(-2f, -2f, 0f),
		new Vector3(-1.5f, 0f, 0f),
		new Vector3(-1f, 2f, 0f),
		new Vector3(-2.5f, 4f, 0f),
		new Vector3(-4f, 5f, 0f)
	};

	private Vector3[] waypoints6 = new Vector3[15]
	{
		new Vector3(1f, -6f, 0f),
		new Vector3(2f, -4f, 0f),
		new Vector3(1.5f, -2f, 0f),
		new Vector3(0.5f, 0f, 0f),
		new Vector3(-1f, 2f, 0f),
		new Vector3(-2f, 3.5f, 0f),
		new Vector3(-1f, 4.5f, 0f),
		new Vector3(0f, 4f, 0f),
		new Vector3(1f, 4.5f, 0f),
		new Vector3(2f, 3.5f, 0f),
		new Vector3(1f, 2f, 0f),
		new Vector3(-0.5f, 0f, 0f),
		new Vector3(-1.5f, -2f, 0f),
		new Vector3(-2f, -4f, 0f),
		new Vector3(-1f, -6f, 0f)
	};

	private Vector3[] waypoints7 = new Vector3[18]
	{
		new Vector3(1f, -6f, 0f),
		new Vector3(2f, -5f, 0f),
		new Vector3(1.5f, -2f, 0f),
		new Vector3(0.5f, 0.5f, 0f),
		new Vector3(-1f, 0.5f, 0f),
		new Vector3(-2f, -2f, 0f),
		new Vector3(-1.5f, -4f, 0f),
		new Vector3(0.5f, -3f, 0f),
		new Vector3(1.5f, -1f, 0f),
		new Vector3(1f, 0f, 0f),
		new Vector3(1.5f, 2f, 0f),
		new Vector3(2f, 4f, 0f),
		new Vector3(1f, 4.5f, 0f),
		new Vector3(-1f, 3.5f, 0f),
		new Vector3(-0.5f, 1f, 0f),
		new Vector3(-1f, -1.5f, 0f),
		new Vector3(-1.5f, -4f, 0f),
		new Vector3(-2f, -6f, 0f)
	};

	private Vector3[] waypoints8 = new Vector3[8]
	{
		new Vector3(4f, 5f, 0f),
		new Vector3(2.5f, 4.5f, 0f),
		new Vector3(1f, 3.5f, 0f),
		new Vector3(0.5f, 2.5f, 0f),
		new Vector3(1f, 1f, 0f),
		new Vector3(2f, 2f, 0f),
		new Vector3(1.5f, 3.5f, 0f),
		new Vector3(0.5f, 4.5f, 0f)
	};

	private Vector3[] waypoints9 = new Vector3[9]
	{
		new Vector3(4f, 5f, 0f),
		new Vector3(2f, 4f, 0f),
		new Vector3(0f, 3f, 0f),
		new Vector3(-2f, 2f, 0f),
		new Vector3(-4f, 1f, 0f),
		new Vector3(-2f, 0f, 0f),
		new Vector3(0f, -1f, 0f),
		new Vector3(2f, -2f, 0f),
		new Vector3(4f, -3f, 0f)
	};

	private Vector3[] waypoints10 = new Vector3[7]
	{
		new Vector3(-1.542058f, 8.624509f, 0f),
		new Vector3(-1.810019f, 6.134484f, 0f),
		new Vector3(-2.092448f, 3.110723f, 0f),
		new Vector3(-1.171749f, 0.3409861f, 0f),
		new Vector3(-2.158933f, -1.840303f, 0f),
		new Vector3(-1.493177f, -4.398856f, 0f),
		new Vector3(-2.906202f, -7.366448f, 0f)
	};

	private Vector3[] waypoints11 = new Vector3[9]
	{
		new Vector3(4f, -4f, 0f),
		new Vector3(2.5f, -3f, 0f),
		new Vector3(0f, -2f, 0f),
		new Vector3(-2f, 0f, 0f),
		new Vector3(-2f, 2f, 0f),
		new Vector3(0f, 4f, 0f),
		new Vector3(2f, 2f, 0f),
		new Vector3(1f, -2f, 0f),
		new Vector3(-1f, -6f, 0f)
	};

	private Vector3[] waypoints12 = new Vector3[5]
	{
		new Vector3(2f, 3.5f, 0f),
		new Vector3(0f, 3.5f, 0f),
		new Vector3(-2f, 3.5f, 0f),
		new Vector3(0f, 3.5f, 0f),
		new Vector3(2f, 3.5f, 0f)
	};

	private Vector3[] waypoints13 = new Vector3[13]
	{
		new Vector3(0f, 4f, 0f),
		new Vector3(-1f, 3.732f, 0f),
		new Vector3(-1.73f, 3f, 0f),
		new Vector3(-2f, 2f, 0f),
		new Vector3(-1.73f, 1f, 0f),
		new Vector3(-1f, 0.268f, 0f),
		new Vector3(0f, 0f, 0f),
		new Vector3(1f, 0.268f, 0f),
		new Vector3(1.73f, 1f, 0f),
		new Vector3(2f, 2f, 0f),
		new Vector3(1.73f, 3f, 0f),
		new Vector3(1f, 3.732f, 0f),
		new Vector3(0f, 4f, 0f)
	};

	private Vector3[] waypoints14 = new Vector3[14]
	{
		new Vector3(4.606626f, 5.462327f, 0f),
		new Vector3(2.411711f, 4.791504f, 0f),
		new Vector3(0.583168f, 3.662116f, 0f),
		new Vector3(-0.6499501f, 2.213881f, 0f),
		new Vector3(-0.5318242f, 0.5601263f, 0f),
		new Vector3(0.6494277f, -0.2667512f, 0f),
		new Vector3(1.712556f, 0.7963771f, 0f),
		new Vector3(0.1217353f, 2.031873f, 0f),
		new Vector3(-1.713078f, 0.9145022f, 0f),
		new Vector3(-2.458405f, -1.1463f, 0f),
		new Vector3(-1.763859f, -3.180326f, 0f),
		new Vector3(0.3197792f, -4.370978f, 0f),
		new Vector3(2.800298f, -3.378768f, 0f),
		new Vector3(4.784717f, -1.543183f, 0f)
	};

	private Vector3[] waypoints15 = new Vector3[12]
	{
		new Vector3(2.830784f, -6.986799f, 0f),
		new Vector3(2.654043f, -5.263566f, 0f),
		new Vector3(2.345865f, -2.847935f, 0f),
		new Vector3(1.593592f, -4.424043f, 0f),
		new Vector3(-0.7493564f, -4.42068f, 0f),
		new Vector3(-1.587759f, -3.104082f, 0f),
		new Vector3(-1.897058f, -1.507803f, 0f),
		new Vector3(-1.101719f, 0.5247277f, 0f),
		new Vector3(0.6215127f, 1.629363f, 0f),
		new Vector3(2.283258f, 2.721217f, 0f),
		new Vector3(1.723064f, 4.413424f, 0f),
		new Vector3(0.04248238f, 5.160349f, 0f)
	};

	public List<Vector3[]> listPath = new List<Vector3[]>();

	private void Awake()
	{
		listPath.Add(waypoints0);
		listPath.Add(waypoints1);
		listPath.Add(waypoints2);
		listPath.Add(waypoints3);
		listPath.Add(waypoints4);
		listPath.Add(waypoints5);
		listPath.Add(waypoints6);
		listPath.Add(waypoints7);
		listPath.Add(waypoints8);
		listPath.Add(waypoints9);
		listPath.Add(waypoints10);
		listPath.Add(waypoints11);
		listPath.Add(waypoints12);
		listPath.Add(waypoints13);
		listPath.Add(waypoints14);
		listPath.Add(waypoints15);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
