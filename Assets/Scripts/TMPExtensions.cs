using TMPro;

public static class TMPExtensions
{
    public static void SetTextAndHidePlaceholder(this TMP_InputField input, string text, UnityEngine.GameObject placeholder)
    {
        input.text = text;
        placeholder.SetActive(false);
    }
}