namespace H.Necessaire.Runtime.UI.Razor.Elements
{
    public class HModalBackDropTapOrEscOptions
    {
        readonly HModalBackDrop owner;
        internal HModalBackDropTapOrEscOptions(HModalBackDrop owner)
        {
            this.owner = owner;
        }

        public void PreventClose()
        {
            owner.canCloseOnTapOrEsc = false;
        }
    }
}
