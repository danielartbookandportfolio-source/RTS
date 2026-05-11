// File: IFSM_State.cs
public interface IFSM_State
{
    void OnEnter();
    void OnUpdate();
    void OnExit();
}