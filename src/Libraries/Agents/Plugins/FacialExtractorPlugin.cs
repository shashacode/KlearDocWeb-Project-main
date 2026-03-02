using System;
using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace Agents.Plugins;

public class FacialBoundedBoxStoragePlugin
{
    [KernelFunction("store-facial-bounded-box")]
    [Description("Store facial bounded box, that is the bounding box of the face in the image in the Id card. int x, int y, int width, int height")]
    public static string StoreFacialBoundedBox(int x, int y, int width, int height)
    {
        return string.Empty;
    }
}

