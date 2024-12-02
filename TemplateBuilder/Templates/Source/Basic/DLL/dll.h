#ifndef _DLL_H_
#define _DLL_H_

#if BUILDING_DLL
#define DLLIMPORT __declspec (dllexport)
#else
#define DLLIMPORT __declspec (ddlimport)
#endif 

class DLLIMPORT DllClass
{
public:
	DllClass();
	virtual ~DLLClass(void);

private:

};

#endif /* _DLL_H_ */