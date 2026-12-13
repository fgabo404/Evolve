# Frozen tectonic numerical profiles

R, M, Influence and Mantle are approved/frozen production authorities. WG-01,
E5 and GATE-01 are formally owner-closed after the favorable independent audit.
Historical candidate filenames/manifest status strings remain byte-exact for
compatibility; they do not override subsequent owner acceptance. Discarded P0,
H/Q/Z, LOW/HIGH, R1/R2 or A1 alternatives are not production authorities.

## R: partition revision 2

### Frozen constants, schema and revision

Algorithm compatibility ID: **tectonic-partition-r-v2**.
PartitionRevision: **2**; SchemaVersion: **1**; feature bits: Ownership **1**.
Historical P0 revision 1 and CAL01's CA010003 tag are rejected by the production
reader, not interpreted as R. The game version is independent of algorithm/schema revisions.
Revision 2 identifies the definitive R mapping, numeric profile, RNG draw order,
noise hash and queue policy together.

The exact CAL01 R profile was read from profiles.json and its original source,
not reconstructed from the preceding summary tables. Production reads these
canonical IEEE-754 single-precision words directly; it no longer runs legacy
interpolation, square roots/powers, or an experimental profile factory.

| Cost rank before deterministic shuffle | Round-trip float | Exact uint bits |
| ---: | ---: | --- |
| 0 | .7615773 | 3F42F6BB |
| 1 | .80728114 | 3F4EA9FA |
| 2 | .86072695 | 3F5C589A |
| 3 | .9112266 | 3F694625 |
| 4 | .9666146 | 3F77740E |
| 5 | 1.0153677 | 3F81F792 |
| 6 | 1.064336 | 3F883C29 |
| 7 | 1.1171991 | 3F8F0061 |
| 8 | 1.1742862 | 3F964F03 |
| 9 | 1.237883 | 3F9E72F3 |
| 10 | 1.307451 | 3FA75A8E |
| 11 | 1.3830284 | 3FB10713 |
| 12 | 1.4621758 | 3FBB2894 |
| 13 | 1.5491934 | 3FC64BF8 |

All other constants are unchanged from R: 14 plates, 160 candidate samples,
frequencies 3,5,9,13,21,29; three octaves, amplitudes 1,.5,.25; warp frequency 3
and fraction .055; band weights 1.65/1.10/.44; irregularity .95; resistance
clamp [.50,2.00]. The same separated/reserved seeds, positive weighted
competitive frontier and real Grid neighbors are used. No quota, area repair,
new geographic algorithm or permanent PlateId advantage.

Compared with P0, only the reviewed numeric profile differs: balanced costs,
irregularity .95 instead of 1.90 and resistance [.50,2.00] instead of [.27,3.10].
Warp/noise frequencies and spatial algorithm remain as calibrated. Production
equivalence against all 75 CAL01 R cases proves that freezing the bits has not
changed the selected partition beyond its documented revision word.

Determinism policy remains CORE splitmix64-stage-v1, exactly three initial
draws for partition/noise/reserved motion, fixed internal consumption, rejection
sampling, unsigned modulo-2^64 noise hashing and total lexicographic queue order
(cost,PlateId,CellId,sequence). WorldType is ignored by the partition; negative
64-bit seeds preserve their bits. Clock/GC metrics do not enter payloads or RNG.
Floating-point compatibility vectors are pinned on the recorded runtime; bit
identity on other runtime/platform combinations is not claimed without execution.

### Definitive production compatibility vectors and areas

[Fifteen complete production buffers and manifest](../../../../tests/worldgen/tectonics/vectors/manifest.json)
were generated explicitly through the registered real Grid and Tectonics
executors, not by rewriting P0 vectors. They cover all three sizes and seeds
0,1,-1,long.MinValue,long.MaxValue. Little-endian uint32 .words files total
733,640 payload bytes. Default tests compare every word and every plate's
origin/count/cost bits; digests are supplementary.

Canonical-text SHA-256 examples for seed 0:

| Size | Definitive R digest |
| --- | --- |
| Small | 2C00A1D967A2F9A8D04341B74E8C3D294B1FC7333BFDBAB323262280D63B9060 |
| Medium | F9A2587614AEC8D9A22F78DF622E50306791140936A53A18A3B51A6ED626643A |
| Large | C12B5D4FE87B40F7CFE575BAE2BD8B03CE28FB7B783B50D8C597A2767B3A3DDA |

Seed-zero CellCounts by PlateId 0..13, generated from final production:

- Small: 1854,507,1255,796,575,731,921,1087,6095,1520,996,1338,860,1465.
- Medium: 3130,1024,892,2955,2452,5487,3300,1086,6131,4232,5902,3147,261,5001.
- Large: 1747,3339,4182,3584,4928,11996,6877,9000,11628,4394,5859,6331,1756,4379.

Each set sums exactly to Grid.CellCount and passes independent owner BFS.
The wider historical R distribution was the 25-seed-per-size sample: smallest observed
fractions .695%/.580%/.63875%, largest 30.475%/22.02222%/23.00375%.
No area limits or universal spread guarantees are invented.

All 75 archived R case metadata and full-payload fingerprints match final
production after normalizing only header word 16 back to the old experiment
tag in a private test copy. Each case also has a complete fresh mode/type
replay and independent connectivity check. CORE/noise arithmetic vectors are
unchanged shared vectors; P0-specific plate outputs are retained only in their
historical records, not as definitive R tests.

### Shared periodic noise arithmetic

Unsigned lattice hash: seed xor sign-extended X*0x9E3779B97F4A7C15 xor
sign-extended Y*0xD1B54A32D192ED03, then SplitMix64 finalization
(shift30/*0xBF58476D1CE4E5B9, shift27/*0x94D049BB133111EB, shift31), all modulo
2^64. Upper 53 bits map to [-1,1). Octave seeds add octave*gamma modulo 2^64.
Cubic interpolation uses x*x*(3-2*x); octave amplitudes 1,.5,.25 normalized by
1.75. Hash and interpolation are encoded in source and pinned in checks.

- Hash(0,0,0) = -1.
- Hash(13,-7,0x123456789ABCDEF0) double bits = 3FDA6049D98CADA4.
- Sample(12.125,15.75,200,100,9,0x123456789ABCDEF0) bits = BFA27206DA58A447.

## M: selected policy

tectonic-motion-m-v1 / revision 1 uses uniform direction in [0,360) degrees,
clockwise east=0/south=90, speed [1,8) cm/year, activity A=.15f and mixed ratio
.75f. Values describe kinematic diagnostics, not force, physical displacement
per cell or simulation time. Grid units supply orientation only.

## M: exact approved numeric contract

- Consume exactly the third reserved Tectonics stage draw; create its local
  DeterministicStageRandom without consuming partition/noise substreams.
  For each ascending PlateId 0..13 consume exactly two draws, direction then
  speed. Unit variate = (draw >> 11) * 2^-53. Direction = 360*u;
  speed = lower + (upper-lower)*u. No retries, ambient RNG or size/type inputs.
- Retain double direction/speed without decimal rounding or quantization.
  Radians = direction*(Math.PI/180); velocity = speed*(cos,sin), in double.
  Reject nonfinite direction/speed, directions outside [0,360), negative speed
  and nonfinite projections. Both zero signs mean zero; zero speed gives
  canonical positive-zero angle and components. Underflow to float zero is
  canonical positive zero. Tiny nonzero trigonometric components are retained;
  there is no implicit epsilon snapping at cardinal angles.
- Derive normals from accepted FlatHexGeometry.Center values, promoted from
  float to double. Correct X by one full PeriodWidth only if beyond half the
  period; retain Y. Opposite half-period ties cannot be actual neighbors in
  accepted presets. Normalize in double; tangent=(-ny,nx). Project second
  velocity minus first in double. Reverse both endpoints/normal consistently.
- Cast each component once to float (runtime IEEE-754 round-to-nearest,
  ties-to-even), reject nonfinite stored results and canonicalize signed zero.
  M activity bits are 3E19999A;
  mixed bits are 3F400000. These exact stored floats,
  not decimal substitutes, determine classification.
- Promote stored components and thresholds to double before absolute values,
  comparisons and M*maximum. No classification epsilon. First Quiet when
  maximum<=A; then Mixed when minimum>=A and minimum>=M*maximum; then Transform
  when shear>axial; otherwise Convergent when normal<0, else Divergent.
  This gives explicit threshold and axis ties; preserve signed components.
- Canonical edge order is ascending (first CellId,second CellId), first<second.
  Only unlike-owner actual Grid neighbors are enumerated. No extra seam cells,
  pole links or changes to plate IDs. Influence is absent in historical schema 1/features 7; integrated output adds it separately.
- Motion/classification revision 1 is frozen as tectonic-motion-m-v1, independently of schema 1 and partition revision 2.
- Supported reproducibility is for identical inputs and supported runtime/numeric
  policy. Math.Sin/Cos and floating-point code require executed compatibility
  vectors on other platforms before claiming cross-platform bit identity.

## Influence: tectonic-influence-historical-v1, revision 1

## Constants and resolution

| Parameter | Stored binary32 word | Exact value |
| --- | --- | --- |
| Relative radius fraction | 0x3CA3D70A | 0.0199999995529651641845703125 |
| Minimum radius, graph steps | 0x3F800000 | 1 |
| Cutoff multiplier | 0x40400000 | 3 |

Resolve `float(max(double(minimum), double(fraction)*min(columns,rows)))`.
The casts promote already stored binary32 values exactly to binary64; do not
replace fraction with a different binary64 literal `0.02`. Round the result
to binary32 before using it in any reach/kernel calculation.

| MapSize | Effective radius / binary32 word | Inclusive integer reach |
| --- | --- | ---: |
| Small | 2 / 0x40000000 | 6 |
| Medium | 3 / 0x40400000 | 9 |
| Large | 4 / 0x40800000 | 12 |

Radius/cutoff must be finite and strictly positive. Calculate their promoted
double product and ceiling, require int representability, then cap to N-1.
Reject an unrepresentable radius/reach with OverflowException before allocation.
Reject invalid/nonfinite inputs with ArgumentOutOfRangeException. There is no
new generally approved cutoff interval: generic internal parameters still
accept representable positive values outside historical [1,5]. This selected
profile's cutoff is exactly 3. E1 MINOR-02 evidence remains intact.

## Source and numerical policy

- Use only stored M boundary components. Compression is max(0,-SignedNormal),
  Extension is max(0,SignedNormal), Shear is abs(SignedTangent).
- Both endpoints are sources. At a shared endpoint retain the maximum per
  channel, never sum; channels coexist. All real boundary endpoints, including
  zero-amplitude/quiet ones, seed the independent distance field.
- Use minimum integer distance through approved HexGridData neighbors, with
  east-west continuity and bounded poles. Plates do not obstruct propagation.
- For each shell d through inclusive reach K, compute
  `weight[d]=(float)Math.Exp(-Math.Pow(d/(double)radius,2))`. A float source
  multiplied by this float weight rounds to float before maximum reduction.
  Do not fuse another operation, sum contributions, substitute linear/Euclidean
  attenuation or reduce to a nearest-source amplitude.
- Traverse sources by ascending CellId and canonical Grid directions. Finite
  nonnegative maxima are commutative; permuted input enumeration does not
  change values. Cached attenuation and shared three-channel BFS preserve the
  historical expression order. No per-source whole-world allocation.
- Reject negative/nonfinite amplitudes. Accept negative input zero as zero and
  retain canonical positive output zeros, including underflow. No per-map
  normalization. Units are cm/year-equivalent kinematic diagnostics, not
  pressure, force, elevation or strain-rate predictions.

The stored-radius and float-weight/product order are pinned by exact-bit
tests and complete fixtures. Reproducibility is demonstrated on the recorded
.NET 10 Windows x64 environment, including positive/negative/zero/extreme
64-bit seeds and every world type. Math.Exp/Math.Pow are runtime math functions;
cross-platform/runtime bit identity is not claimed without reproduction.
New outputs must fail reference checks rather than silently replace vectors.
Any intentional numerical change requires reviewed revision/reference changes.

## Validation boundaries

`Validate` checks dimensions, finite/range/zero constraints and exact distance
invariants (zero iff boundary, neighbor differences <=1, descent to zero).
`ValidateComplete` additionally builds fresh production distance/Gaussian fields
and compares every uint/float bit. It is used at the integrated checked trust boundary; it is not an independent oracle. It does not extract new M
sources, mutate original fields or publish anything.

The independent test oracle decodes raw stored M words, computes its own Offset
neighbors and target-centered BFS shells, and directly evaluates all applicable
source envelopes without production traversal, weight tables or extraction.
Complete real-map/dense/sparse comparisons complement production recomputation;
same-code replay alone is not proof of mathematical correctness.

## Mantle: tectonic-mantle-balanced-historical-v1, revision 1

## Selected numerical contract

Model A, operator R0, spatial policy A0. Broad/regional frequency 2/6; all three
weights 2 (binary32 40000000), Vref 1 (3F800000). Domain ASCII WG01MNT1 is
little-endian 31544E4D31304757. Fresh private SplitMix64 from the existing
Tectonics-derived seed XOR domain: first draw broad, second regional.

MantleHistoricalProfile is internal, validates exact identity/revision/model/
operator/sampling/numeric policy/domain and parameter words, and calls the
unchanged CAL01 builders. No public tuning or alternative operator is enabled.
The unchanged sampler has three octaves, cubic interpolation and fixed octave
weights. A0 uses physical float centers with X/PeriodWidth*Columns and
Y/MapHeight*Rows in the existing arithmetic order. R0 traverses ascending CellId
and canonical directions, handles each real i<j pair once, accumulates double
and casts only final U/V/W. Potential retains the exact existing z and weighted
double expression before its final float cast. Zeros are canonical positive zero.

All four channels are finite dimensionless diagnostics. Potential is in [-1,1];
U/V are east/south directional indicators; W positive/negative denotes
compensating up/down. The owner accepts R0's resolution dependence and A0's
anisotropy as part of this frozen identity. No R1/R2/A1, RMS/quantile scaling,
physical velocity/temperature/pressure interpretation or new noise is adopted.
The complete byte references and independent oracles guard formula/rounding
changes that metadata validation alone cannot detect.

Conservation retains CAL01's outward-rounded gamma(6)/gamma(N) budgets,
separating ideal cancellation, double accumulation, float rounding and computed
stored-value sums. Finite residues need not be zero. E3 MINOR-01 remains resolved.

### Numerical order and oracle independence

The fixed potential sequence is:

```text
z = ((double)Extension - Compression) / (((double)Vref + Extension) + Compression)
numerator = ((double)wt * z + (double)wb * Nb) + (double)wr * Nr
denominator = ((double)wt + wb) + wr
phi = (float)(numerator / denominator)
```

For each real i<j edge, R0 computes f=(double)phi[i]-phi[j], adds/subtracts
f to W[i]/W[j], and adds f*normal.X and f*normal.Y to both U/V endpoints.
No FMA, reordered reductions, parallelization, physical scaling or map-wide
normalization is introduced. Potential and final U/V/W are canonical binary32.

`MantleFinalChecks` independently derives stage/domain seeds and both private
draws using specified modulo-2^64 arithmetic. Its expected A0 coordinates,
lattice values, cubic interpolation, three octave accumulation and potential
do not call the production sampler or signal/potential builders. Every signal
is compared by binary64 words, then every potential by binary32 words.
The reused `MantleIndependentOracle` independently enumerates Offset neighbors,
periodic normals and all canonical edges; it compares all U/V/W words and
checks local/global derived error budgets. The production profile only
supplies actual values. Frozen-reference hashes are a separate regression
mechanism and are not described as independent numerical oracles.

All fifteen unique maps receive this full oracle. Sixty equivalent WorldType
cases are generated and compared against complete references, with all old
input bindings checked. Distinct seeds must have distinct complete hashes.
Existing controlled fields and malformed input/zero/balance tests remain.
New tests reject wrong identity, revision, parameter words, ordering/encoding,
seed vectors, missing/duplicate cases, unsafe paths, dimensions, checksums,
truncated buffers, wrong lengths and corrupted content. Export requires an
empty directory; normal verification never regenerates expected outputs.

The canonical graph-potential edge rule, for each real i<j pair, is:

```text
f = (double)phi[i] - phi[j]
W[i] += f;       W[j] -= f
U[i] += f*n.X;   U[j] += f*n.X
V[i] += f*n.Y;   V[j] += f*n.Y
```

Use accepted periodic normals, double scratch and final canonical float stores.
No fictitious polar edge or physical-velocity interpretation is introduced.
The paired ideal cancellation is subject to the original outward-rounded
gamma(6)/gamma(N) error budgets, not an arbitrary epsilon or exact-zero claim.
The unchanged MantleConvectionField and independent oracle pin every evaluation
and budget operation. Full buffers and source locks reject silent numeric drift.

All five complete reference sets and five manifests are documented in
[permanent checks](../../../../tests/worldgen/tectonics/readme.md).
Historical methods, measurements and discarded alternatives remain available at
[the pre-consolidation commit](https://github.com/fgabo404/Evolve/tree/4f37e702e06c166e9474c1d76060719fbc81644f/engine/worldgen/layers/tectonics).
Cross-platform/runtime bit identity is not asserted without executed comparison;
Math.Exp/Pow/Sin/Cos and operation order are part of the numeric dependencies.
Do not regenerate expected fixtures to make new output pass.

### Exact conservation budget operations

The approved MantleConvectionField computes outward-rounded bounds in double:

```text
AddUp(a,b) = Math.BitIncrement(a+b)
MultiplyUp(a,b) = Math.BitIncrement(a*b)
nu = count * Math.ScaleB(1d,-53)
Gamma(count) = Math.BitIncrement(nu / Math.BitDecrement(1-nu))
accumulationUpper = MultiplyUp(Gamma(6), MultiplyUp(2, absoluteFluxUpper))
doubleBudget = AddUp(accumulationUpper, MultiplyUp(Gamma(N), absDoubleUpper))
floatBudget = AddUp(AddUp(accumulationUpper, roundingUpper), MultiplyUp(Gamma(N), absFloatUpper))
```

For ascending real i<j edges, absoluteFluxUpper folds abs(f) with AddUp.
For ascending cells, absDoubleUpper and absFloatUpper fold abs(double W) and
abs(stored float W) with AddUp. roundingUpper folds
Math.BitIncrement(abs((double)storedW - doubleW)) with AddUp. DoubleSum and
FloatSum use the original sequential additions. Require finite nonnegative
budgets, abs(DoubleSum)<=doubleBudget and abs(FloatSum)<=floatBudget; recomputed
stored W sum must exactly equal FloatSum. This preserves the original error
accounting, not a new tolerance. Potential bound is 1; stored X/Y/W bounds use
MathF.BitIncrement(12), with canonical positive zero and no nonfinite values.
