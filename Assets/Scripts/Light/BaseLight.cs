public class BaseLight : LightSource
{
    protected override bool ShouldBeLit() // kamp ateşi her zaman yanar
    {
        return true;
    }
}
