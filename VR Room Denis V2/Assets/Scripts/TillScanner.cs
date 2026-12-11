using UnityEngine;
using TMPro;

public class TillScanner : MonoBehaviour
{
    public TMP_Text priceDisplay;

    private void OnTriggerEnter(Collider other)
    {
        Product product = other.GetComponentInParent<Product>();

        if (product != null)
        {
            priceDisplay.text = product.productName
                + "\n€" + product.price.ToString("F2");
        }
    }
}
