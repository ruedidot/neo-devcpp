#include "dll.h"
#include <Windows.h>

DllClass::DllClass()
{

}

DllClass::~DLLClass()
{

}

BOOL APIENTRY DllMain(HINSTANCE hInst	/* Library instance handle */,
					  DWORD reason		/* Reason this function os being called */,
					  LPVOID reserved	/* Not used */)
{
	switch (reason)
	{
	case DLL_PROCESS_ATTACH:
		break;
	case DLL_PROCESS_DETACH:
		break;
	case DLL_THREAD_ATTACH:
		break;
	case DLL_THREAD_DETACH:
		break;
	}

	/* returns TRUE on success, FALSE on failure */
	return TRUE;
}
}