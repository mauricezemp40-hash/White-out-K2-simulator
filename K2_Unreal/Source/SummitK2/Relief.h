#pragma once
#include "Surface.h"
namespace VeyraMesh {
 enum { Axe=0, Clip, Crampon, Flutes, Gneiss=9, Count=13 };
 bool Place(FForm& G,int Kind,V3 P,V3 X,V3 Y,V3 Z,FLinearColor Accent=FLinearColor(.018,.257,.287));
}

