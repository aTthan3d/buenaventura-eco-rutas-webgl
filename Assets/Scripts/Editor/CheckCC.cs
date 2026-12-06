#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
public class CheckCC : MonoBehaviour {
    [MenuItem("Herramientas/Check CC")]
    public static void Check() {
        GameObject p = GameObject.Find("aTthan_Principal");
        if(p!=null){
            CharacterController cc = p.GetComponent<CharacterController>();
            Debug.Log($"CC Height: {cc.height}, Center: {cc.center}, Radius: {cc.radius}");
        }
    }
}
#endif
