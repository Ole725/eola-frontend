using System.Collections.Generic;
using UnityEngine;

namespace _Colab.Scripts.AssetLibrary
{
    /// <summary>
    /// Asset library is a collection of AssetLibraryObjects.
    /// </summary>
    public class AssetLibrary : ScriptableObject
    {
        public List<AssetLibraryObject> Assets;
    }
}