using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IListUI
{
    public List<IListItemUI> listItem { set; get; }
    // Start is called before the first frame update
    public void RemoveAt(int id)
    {
        int index = listItem.FindIndex(i => i.Data.id == id);
    }
}
