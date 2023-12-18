using System.Collections;
using System.Collections.Generic;
using UnityEngine;


    public interface IListItemUI
    {
        IBaseModel Data { get; set; }
    }

    public interface IBaseModel
    {
        int id { get; set; }
    }
