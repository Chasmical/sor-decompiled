# SoR Decompiled

Streets of Rogue's C# assembly decompiled with [dnSpyEx](https://github.com/dnSpyEx/dnSpy),
for modding reference and study.

## Notes about the decompiled code

When you see a giant tree of `if`s, preceded by `<PrivateImplementationDetails>.ComputeStringHash`,
be aware that this used to be a regular `switch`. I'm not sure what exactly causes this (C# compiler
or the Unity build plugin or whatever).

```cs
uint num = <PrivateImplementationDetails>.ComputeStringHash(agentName);
if (num <= 503018864U)
{
    if (num != 292450146U)
    {
        if (num != 500517340U)
        {
            if (num == 503018864U)
            {
                if (agentName == "Ghost")
                    /* ... */
            }
        }
        else if (agentName == "ButlerBot")
            /* ... */
    }
    else if (agentName == "Hologram")
        /* ... */
}
/* ... */
```

Some modern C# language features may also be missing, replaced with their lowered versions, due to
the limitations of the decompiler, and also due to the fact that some of the features don't include
any relevant information in the metadata to faithfully re-create the originally used syntax.

And, needless to say, any comments, doc-comments, whitespace, and information about indentation or
code organization (partial classes split into multiple files) are lost when the game is compiled.
