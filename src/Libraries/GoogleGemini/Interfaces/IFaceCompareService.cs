namespace GoogleGemini.Interfaces;

public interface IFaceCompareService
{
    Task<double> CompareFacesAsync(byte[] croppedImage, byte[] cameraImage);
}
