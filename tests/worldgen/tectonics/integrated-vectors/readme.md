# Complete schema-2 tectonic reference buffers

E4-01, normal Tectonics schema 2/features 31, pending independent audit and owner acceptance.
Frozen inputs: R revision 2, M revision 1, HISTORICAL Influence revision 1, BALANCED Model A/R0/A0 Mantle revision 1.
Every file contains the entire CellId-ordered uint32 little-endian payload, losslessly Brotli compressed.
The complete header, R/M prefix, Influence, Mantle and twelve profile words are included.
Manifest SHA-256 covers both complete logical bytes and physical compressed bytes.

Fifteen size/seed maps represent sixty independently executed WorldType cases; equivalent type buffers are not duplicated.
All sixty original R/M/Influence/Mantle files remain unchanged in their separate folders.
R/M projection resets only canonical legacy headers/lengths; every original word is compared.
All Influence/Mantle words match their full frozen references before authoring and during normal checks.
Never replace references automatically after a mismatch; updates need explicit review/authorization.

[Report and reproduction](../../../../engine/worldgen/layers/tectonics/e4-01.md).

| Size | Signed seed | Complete raw bytes | Raw SHA-256 |
| --- | --- | ---: | --- |
| Small | 0 | 698024 | C6C52BDF26EDA248667C1C56EE48C7D570405F3C2333C98789EC6B8241857F59 |
| Small | 1 | 699744 | 2FFA31F5B36469913F3DE4B3A8862144432E7BCC8F0680CCA584EBAD9BCAB125 |
| Small | -1 | 697144 | 49F3937C729A0F1FCB109E6551FEE6D7C5E6C95CE93FB8091E820991D47A0A85 |
| Small | -9223372036854775808 | 696964 | 1376239ADB980D36DA622EF8F2265E9083A72042934385BE964BA70E9BC1F976 |
| Small | 9223372036854775807 | 698844 | 658B39CB79C4B888F2CC3422432A863603133A57200BF45B66CB50ED1A0F13C6 |
| Medium | 0 | 1541984 | FF432D0FAD3236F48EB7F3372749F857D569C1D1F5299DF3481C35F564D772DA |
| Medium | 1 | 1544964 | 9609A568F15C518D52E45FF0E27A11F0D1523764B9D0997108EAB4603282B990 |
| Medium | -1 | 1543084 | 9154F2EF4838CADF5E00CA294C50775049ACB0760FB19804B5209CC46472C188 |
| Medium | -9223372036854775808 | 1544624 | 7A2DA5DD1E59A3C39B598F20E736F6359EECBFA0AFDF2B9C394488AAB41286F3 |
| Medium | 9223372036854775807 | 1542964 | 4421B77A005F00142BE8CE6E8AA2C33B4B936D6C9EBA6295984CCB89D0B7AECB |
| Large | 0 | 2719504 | E1639AE19967DC3C0B286A070800CB97CF145095880CB33FF4E4938517B69409 |
| Large | 1 | 2718384 | 2715CEFA32BF9DE64D4FAED9A6715733EE0E6FAA3572A8A6A0E4064896DBD0C7 |
| Large | -1 | 2714464 | 29A168CEC214B0CB8741B08A383C9710CEEAC4520E6AA2C2B6996F4A387C9990 |
| Large | -9223372036854775808 | 2715424 | 5D625FC9FD93EF8A11786355AF9D577A6DBDE1B3BE08CD4F377DB6C4ABA27D5B |
| Large | 9223372036854775807 | 2718064 | 9D6A6F835206AFC16949542CD6544EDADD00D74AACB9402AC6A79B61ED568D72 |
