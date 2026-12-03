using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public void OnLevelOneCLicked()
    {
        print("start level one");
        ShopInventory.SetSelectedLevel(1);
        SceneManager.LoadScene("Combat"); // fixme- make unique for level 1 enemy lineup
    }

    public void OnLevelTwoClicked()
    {
        print("start level two");
        ShopInventory.SetSelectedLevel(2);
        SceneManager.LoadScene("Combat"); // fixme-make unique for level 2 enemy lineup
    }
    public void OnLevelThreeClicked()
    {
        print("start level three");
        ShopInventory.SetSelectedLevel(3);
        SceneManager.LoadScene("Combat"); // fixme-make unique for level 3 enemy lineup
    }
}
