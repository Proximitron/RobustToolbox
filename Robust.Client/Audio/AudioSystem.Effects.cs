using Robust.Client.Audio.Effects;
using Robust.Shared.Audio.Effects;
using Robust.Shared.Audio.Components;
using Robust.Shared.GameObjects;

namespace Robust.Client.Audio;

public sealed partial class AudioSystem
{
    protected override void InitializeEffect()
    {
        base.InitializeEffect();
        SubscribeLocalEvent<AudioEffectComponent, ComponentAdd>(OnEffectAdd);
        SubscribeLocalEvent<AudioEffectComponent, ComponentShutdown>(OnEffectShutdown);

        SubscribeLocalEvent<AudioAuxiliaryComponent, ComponentAdd>(OnAuxiliaryAdd);
        SubscribeLocalEvent<AudioAuxiliaryComponent, AfterAutoHandleStateEvent>(OnAuxiliaryAuto);
    }

    private void OnEffectAdd(EntityUid uid, AudioEffectComponent component, ComponentAdd args)
    {
        // Without EFX (e.g. an old Creative OpenAL) creating a real effect only fills the log with AL errors.
        component.Effect = _audio.IsEfxSupported ? new AudioEffect(_audio) : new DummyAudioEffect();
    }

    private void OnEffectShutdown(EntityUid uid, AudioEffectComponent component, ref ComponentShutdown args)
    {
        if (component.Effect is AudioEffect effect)
        {
            effect.Dispose();
        }
    }

    private void OnAuxiliaryAdd(EntityUid uid, AudioAuxiliaryComponent component, ComponentAdd args)
    {
        component.Auxiliary = _audio.IsEfxSupported ? new AuxiliaryAudio(_audio) : new DummyAuxiliaryAudio(); // Starlight-edit: tracked for device rebuilds.
    }

    private void OnAuxiliaryAuto(EntityUid uid, AudioAuxiliaryComponent component, ref AfterAutoHandleStateEvent args)
    {
        if (TryComp<AudioEffectComponent>(component.Effect, out var effectComp))
        {
            component.Auxiliary.SetEffect(effectComp.Effect);
        }
        else
        {
            component.Auxiliary.SetEffect(null);
        }
    }

    public override void SetAuxiliary(EntityUid uid, AudioComponent audio, EntityUid? auxUid)
    {
        base.SetAuxiliary(uid, audio, auxUid);
        if (TryComp<AudioAuxiliaryComponent>(audio.Auxiliary, out var auxComp))
        {
            audio.Source.SetAuxiliary(auxComp.Auxiliary);
        }
        else
        {
            audio.Source.SetAuxiliary(null);
        }
    }

    public override void SetEffect(EntityUid auxUid, AudioAuxiliaryComponent aux, EntityUid? effectUid)
    {
        base.SetEffect(auxUid, aux, effectUid);
        if (TryComp<AudioEffectComponent>(aux.Effect, out var effectComp))
        {
            aux.Auxiliary.SetEffect(effectComp.Effect);
        }
        else
        {
            aux.Auxiliary.SetEffect(null);
        }
    }
}
