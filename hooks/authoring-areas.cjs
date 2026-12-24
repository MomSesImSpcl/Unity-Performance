// Content and editor-workflow areas: the words in a request, and the Unity asset types, that point to each
// area's authoring topics. Shared by prompt-route.cjs (UserPromptSubmit) and asset-route.cjs (PostToolUse).
// Each area is announced at most once per session (marker file in the system temp folder) to save context.
// A file name alone is an authoring topic; a path with a folder (rendering-engine/x.md) is relative to knowledge/.
const fs = require('fs');
const os = require('os');
const path = require('path');
const { OVERRIDES_FILE, readOverrides, describe } = require('./package-overrides.cjs');

/**
 * One content, editor-workflow or performance area.
 * @typedef {object} Area
 * @property {string} name The area's name, also its key in the per-session marker file.
 * @property {string[]} files The area's topic files, resolved by {@link topicPath}.
 * @property {string[]} [packages] Unity packages the area covers besides the ones its topic files name.
 * @property {RegExp} words Words in a request that point to the area.
 * @property {string[]} ext Lower-case asset file extensions, with the dot, that point to the area.
 */

/** Words that turn an everyday noun ("card", "water", "button") into a request about its look. */
const CUE = 'looks?|looking|shaders?|materials?|effects?|vfx|visual\\w*|appear(?:ance|s)?|styl(?:e|ish|i[sz]ed)|realistic\\w*|real|cartoon\\w*|glow\\w*|shin(?:e|es|y|ing)|shimmer\\w*|sparkl\\w*|glitter\\w*|gleam\\w*|glint\\w*|glossy|matte|reflect\\w*|refract\\w*|transparen\\w*|translucen\\w*|see[- ]through|ripp?l\\w*|swirl\\w*|flicker\\w*|puls(?:e|es|ing)|shiver\\w*|wobbl\\w*|distort\\w*|blur\\w*|frost\\w*|scratch\\w*|polish\\w*|rust\\w*|wet|worn|bubbl\\w*|flow(?:s|ing)?|slosh\\w*|rainbow|tint\\w*|gradients?|outlin\\w*|fuzzy|magical|sheen|blend(?:s|ing)?|spin(?:s|ning)?|bright\\w*|semi[- ]?transparent|lights? running|running lights?';
/**
 * Builds the pattern of a look area: `always` matches alone, `withCue` only when the request also has a {@link CUE}.
 * @param {string} always Alternatives that name a look by themselves, such as `lava|caustics`.
 * @param {string} withCue Everyday nouns that also occur in requests about code or data.
 * @returns {RegExp} The case-insensitive pattern for `words`.
 */
const look = (always, withCue) => new RegExp(`\\b(?:${always})\\b|^(?=[\\s\\S]*\\b(?:${CUE})\\b)[\\s\\S]*\\b(?:${withCue})\\b`, 'i');
/** Things a visual effect shows. Alone they are ambiguous ("explosion damage", "web portal"), see {@link EFFECT_REQUEST}. */
const EFFECT = '(?:(?:camp|bon)?fires?(?! (?:rate|button|mode|input|point|event))|torch(?:es)?|flames?|embers?|smoke|steam|exhaust|sparks?|sparkles?|glitter|confetti|fireworks?|fireballs?'
  + '|explosions?|shockwaves?|debris|muzzle flash(?:es)?|lightning|electricity|rain(?:ing|drops?)?|snow(?:ing|flakes?)?|blizzards?|hail|(?:sand)?storms?|tornado(?:e?s)?'
  + '|fog|mist|dust|clouds?(?! (?:save|build|code|service))|splash(?:es)?|waterfalls?|bubbles|fireflies|leaves fall\\w*|falling (?:leaves|petals)|ash(?:es)?|novas?|burst(?:s|ing)? (?:of|with)|auras?|glow(?:ing|s)?|portals?|slash(?:es)?|swoosh(?:es)?|trails?'
  + '|beams?|lasers?|holograms?|force ?fields?|shield (?:bubble|hit|impact|ripple)s?|swarms?|black holes?|nebulas?|galax(?:y|ies)|magic(?:al)?|spells?|disintegrat\\w+|(?<!status |sound |side |audio |processing |screen )effects?)';

/** Requests to create or judge an effect: a clear VFX term, a creation verb with an effect, an effect that looks wrong, or items flying to the UI. */
const EFFECT_REQUEST = new RegExp([
  `\\b(?:vfx|visual effects?|particles?|(?<!audio |sound )emitters?|sub[- ]?emitters?|texture sheet animation|trails? renderer|flipbooks?|${EFFECT} (?:vfx|(?:visual )?effects?))\\b`,
  `\\b(?:creat\\w*|add|adding|mak(?:e|ing)|build|design|generate|give|show|spawn|put|needs?|want|improve|polish)\\b(?![^.?!\\n]*\\b(?:damage|cooldowns?|calculat\\w*|class|enum|interface|tests?|charts?|dashboard|login|authentication|payments?|sav(?:e|es|ing)|sounds?|audio|types?|stats?|costs?|data)\\b)[^.?!\\n]{0,60}?\\b${EFFECT}\\b`,
  `\\b${EFFECT}\\b[^.?!\\n]{0,40}\\b(?:looks?|pops?|flickers?|disappears?)\\b`,
  '\\b(?:coins?|gems?|stars|hearts|xp|orbs?)\\b[^.?!\\n]{0,30}\\b(?:fly|flies|flying|float|travel)\\b',
].join('|'), 'i');

/** The rest of a sentence, so that two words count only when they stand in the same one; the limit keeps long pasted text fast. */
const SAME = '[^.?!\\n]{0,200}';
/** Words for a frame that takes too long. */
const SLOW = '(?:slow\\w*|lag(?:s|gy|ging)?|stutter\\w*|fps|frame ?(?:rate|time|drop)s?|perform(?:s|ance)|optimi[sz]\\w*|gpu|cpu|\\d+ ?(?:fps|ms))';
/** Light sources and shadows in everyday words; "light" alone is left out ("light theme", "light attack"). */
const LIGHTS = '(?:lights|(?:point|spot|area|directional|realtime|real-time|dynamic|mixed) light|lighting|lamps?|torch(?:es)?|lanterns?|candles|(?:head|street|spot|point|flash)lights?|(?:my|the) sun|sunlight|shadows|shadow (?:maps?|cast\\w*|pass|distance|quality))';
/** Requests about slow lights or shadows, or how many are possible; not the price of a torch in a shop, and not 2D lights, which have their own page. */
const SLOW_LIGHTS = new RegExp(`(?:^|[.?!\\n])(?!${SAME}\\b(?:2d|shop|craft\\w*|inventory|mana|cooldowns?|gold|coins?|lightmaps?|bak(?:e|ing))\\b)(?:`
  + `(?=${SAME}\\b${SLOW}\\b)${SAME}\\b${LIGHTS}\\b`
  + `|(?=${SAME}\\b(?:expensive|cheap(?:er)?|costs?|fast(?:er)?|too many|how many|heavy)\\b)${SAME}\\b(?:lights|lighting|lamps?|headlights?|realtime light|shadows|shadow cast\\w*)\\b)`, 'i');
/** Shadows that look wrong. A wanted style ("retro shadows") is a look, see {@link matchAreas}. */
const WRONG_SHADOWS = new RegExp(`\\bshadows?\\b${SAME}\\b(?:block(?:y|iness)|pixelat\\w*|jagged|jaggies|blurr?y|flicker\\w*|crawl\\w*|shimmer\\w*|jitter\\w*|swim(?:s|ming)?|pop(?:s|ping)?|disappear\\w*|vanish\\w*|missing|detached|float(?:s|ing)?|strip(?:es|ed)|acne|cut off|offset|line up)\\b`
  + `|\\b(?:blocky|pixelated|jagged|blurry|flickering|crawling|shimmering|striped|missing|no) shadows?\\b|\\b(?:stops?|stopped|(?:do|does)(?:n't| not)|not|never) cast(?:s|ing)?\\b${SAME}\\bshadows?\\b`, 'i');

/** Moods and styles of a whole picture. Alone they are ambiguous ("fantasy item", "cold start"), see {@link LOOK_REQUEST}. */
const MOOD = '(?:dark(?:er)?|grim|gritty|bleak|mood(?:y|ier)|atmospheric|dream(?:y|like)|cinematic|noir|horror|spooky|creepy|scary|fantasy|cyberpunk|neon|sci-?fi|co[sz]y|warm(?:er)?|cold(?:er)?|snowy|sunset|desert|arctic|toxic'
  + '|vintage|retro|comic(?: book)?|anime|cartoon|pastel|pixel[- ]?art|polished|flat|dull|boring|washed[- ]out|old (?:movie|film|tv|television|tube|monitor|photo|camera|console)s?)';

/** Post-processing terms and effects that always cover the screen. */
const SCREEN_EFFECT = '\\b(?:post[- ]?process\\w*|volume profiles?|global volume|local volume|colou?r[- ]grad\\w*|graded|luts?|colou?r lookup|bloom|ssao|ambient occlusion|lens (?:flares?|distortion|dirt)|god ?rays|light shafts|motion blur|tone ?mapp\\w*|vignettes?|depth[- ]of[- ]field|bokeh|film grain|chromatic aberration|tilt[- ]shift|letterbox)\\b'
  + '|' + '\\b(?:(?:full[- ]?)?screen (?:effects?|shaders?|pass(?:es)?)|shockwaves?|crt|vhs|scanlines?|glitch(?:es|y)? (?:effect|look|screen)|posteri[sz]\\w*|night (?:vision|goggles)|(?:thermal|heat|x-?ray|infra-?red) vision|detective (?:mode|vision)|bullet[- ]time|slow[- ]?mo(?:tion)?|speed ?lines|(?:almost|nearly) dead|near death|low[- ]health (?:screen|effect|feedback|look)|little life|drunk|dizzy|hallucinat\\w*|under ?water|time (?:stops?|freezes?))\\b';

/** The whole picture as the subject of a request, not the place of an object ("the trees in my game"). */
const PICTURE = '(?<!\\b(?:in|of|for|on) (?:my|the|our|this) (?:[23]d[- ])?)\\b(?:games?|scenes?|levels?|worlds?|pictures?|images?|screens?|everything|environments?|atmosphere|mood)';

/** Requests for the look of the whole picture: a post-processing term, a mood with a look word, a picture that looks wrong, or something the screen does. */
const LOOK_REQUEST = new RegExp([
  SCREEN_EFFECT,
  `\\b${MOOD}\\b[^.?!\\n]{0,40}\\b(?:looks?|moods?|feel(?:ing|s)?|atmosphere|vibes?|aesthetics?|scenes?|palettes?|visual style)\\b`,
  `\\b(?:looks?|feels?)\\b[^.?!\\n]{0,30}\\b${MOOD}\\b`,
  '\\b(?:make|give|want|get)\\b(?![^.?!\\n]*\\b(?:class|code|methods?|functions?|buttons?|inspector|windows?|tables?|tests?)\\b)[^.?!\\n]{0,60}\\blooks? (?:like|more|less|better|good|nice|cool)\\b',
  '\\b(?:scene|game|level|everything|picture|image)\\b[^.?!\\n]{0,20}\\blooks? (?:different|wrong|bad|ugly|cheap|gr[ae]y)\\b',
  '\\b(?:colou?rs?|picture|image|(?<!loading |login |home |splash |title )screen|scene|shadows|highlights|everything)\\b[^.?!\\n]{0,40}\\b(?:washed[- ]out|too (?:dark|bright|gr[ae]y|saturated|yellow|blue|green|red|orange|pink|pale|cold|warm)|desaturat\\w*|over-?exposed|blown out|black and white|gr[ae]yscale|glow\\w* too)\\b',
  '\\b(?:lights?|lamps?|neon|everything)\\b[^.?!\\n]{0,20}\\bglow\\w*\\b',
  '(?<!loading |login |home |splash |title )\\b(?:screen(?: edges?)?|picture|camera image|background)\\b[^.?!\\n]{0,40}\\b(?:turns?|go(?:es)? (?:red|black|dark|white|gr[ae]y)|flash(?:es)?|puls\\w+|distort\\w*|warps?|ripples?|blur\\w*|fades?|wobbl\\w*|shimmers?)\\b',
  '\\b(?:blur\\w*|fad(?:e|es|ing)(?! (?:in|out)? ?the (?:music|sound|audio|volume))|distort\\w*|desaturat\\w*|tint|darken|ripples?)\\b[^.?!\\n]{0,40}\\b(?:screen|background|picture|scene|everything|the (?:game|rest|world)|to (?:black|white))\\b',
  `\\b(?:make|give|want|get)\\b[^.?!\\n]{0,40}${PICTURE}\\b[^.?!\\n]{0,20}\\blooks?\\b(?! (?:at|for|up|into|through|over)\\b)`,
  `${PICTURE}\\b[^.?!\\n]{0,20}\\blooks? like\\b|\\b(?:colou?r|light(?:ing)?) moods?\\b`,
  '\\b(?:worlds?|scenes?|everything)\\b[^.?!\\n]{0,20}\\b(?:turns?|go(?:es)?|becomes?) (?:red|black|dark|white|gr[ae]y|blurry|colou?rless)\\b',
  '\\b(?:haze|mist|rain|snow|dust|dirt|frost|ice|blood|cracks|drops|poison\\w*|frozen|burning|stunned|confused)\\b[^.?!\\n]{0,40}\\b(?:screen|lens)\\b|\\b(?:warp|bend|distort)\\w*[^.?!\\n]{0,15}\\bview\\b',
  '\\bcolou?rs? (?:should |must |needs? to )?(?:change|shift|fade)\\b|\\b(?:lose|keep)s?\\b[^.?!\\n]{0,12}\\bcolou?rs?\\b',
  '\\b(?:transition|blend)\\w*\\b[^.?!\\n]{0,30}\\b(?:environments?|biomes?|areas?|moods?|weather)\\b',
  '\\b(?:visible|see|show|outlines?|silhouettes?)\\b[^.?!\\n]{0,40}\\b(?:through|behind) (?:the )?walls?\\b',
].join('|'), 'i');

/**
 * Every area with its topic files, request words and asset extensions.
 * @type {Area[]}
 */
const AREAS = [
  { name: 'animation import and rigs', files: ['animation-import-rigs.md'],
    words: /\b(import (?:an? )?animations?|animation import|fbx|rig type|humanoid|generic rig|avatar|retarget\w*|mixamo|mocap|motion capture|blend ?shapes?|shape keys?|morph targets?|split clips?)\b/i,
    ext: ['.fbx'] },
  { name: 'Animator and Animation window', files: ['animation-animator-setup.md'],
    words: /\b(animat(?:e|es|ed|ion|ions|or|or controller)|blend ?trees?|avatar masks?|root motion|keyframes?|animation events?|animation window|dopesheet|has exit time|any state)\b/i,
    ext: ['.anim', '.controller', '.overridecontroller', '.mask'] },
  { name: 'Animation Rigging and Timeline', files: ['animation-rigging-timeline.md'], packages: ['com.unity.animation.rigging', 'com.unity.timeline'],
    words: /\b(timeline|cutscenes?|playable director|signal (?:track|emitter)s?|animation rigging|ik|inverse kinematics|rig builder|two bone ik|multi-aim)\b/i,
    ext: ['.playable', '.signal'] },
  { name: 'Cinemachine, Recorder and FBX Exporter', files: ['animation-cameras-recorder.md'], packages: ['com.unity.cinemachine', 'com.unity.recorder', 'com.unity.formats.fbx'],
    words: /\b(cinemachine|virtual cameras?|follow camera|camera blends?|unity recorder|record (?:a )?(?:video|trailer)|image sequence|fbx exporter|export to fbx)\b/i,
    ext: [] },
  { name: 'shader creation', files: ['shader-authoring/workflow.md', 'shader-recipes/INDEX.md'], packages: ['com.unity.shadergraph'],
    words: /\b(shaders?|shader ?graph|hlsl|shaderlab|sub ?graphs?|custom function node|shader keywords?|shader variants?|multi_compile|shader_feature|magenta|visual effects?|(?:make|give|want|needs? to|should|could)\b(?![^.?!\n]*\b(?:class|code|methods?|functions?)\b)[^.?!\n]{0,80}\blook\b(?! (?:at|for|up|into|through|over)\b))\b/i,
    ext: ['.shadergraph', '.shadersubgraph', '.shader', '.hlsl', '.cginc'] },
  { name: 'Shader Graph construction', files: ['shader-authoring/shader-graph.md'],
    words: /\b(shader ?graph|sub ?graphs?|custom function node)\b/i,
    ext: ['.shadergraph', '.shadersubgraph'] },
  { name: 'handwritten shaders and templates', files: ['shader-authoring/urp-hlsl.md', 'shader-authoring/templates.md'],
    words: /\b(hlsl|shaderlab|(?:handwritten|custom|new) shaders?|shader (?:includes?|templates?|files?))\b/i,
    ext: ['.shader', '.hlsl', '.cginc'] },
  // One area per recipe family, in everyday words: `look(always, withCue)`.
  { name: 'card and item frame looks', files: ['shader-recipes/card-foil.md', 'shader-recipes/card-borders.md', 'shader-recipes/card-depth.md'],
    words: look('holo(?:graphic|foil)? (?:trading )?cards?|foil cards?|(?:rainbow|holo\\w*) foil|card (?:foil|shine|flip|parallax|borders?|frames?|rarity)|parallax artwork', 'cards?|foil|(?:item|inventory|loot|rarity) (?:frames?|borders?|slots?|icons?)'),
    ext: [] },
  { name: 'card tilt and hover', files: ['shader-recipes/card-tilt-interaction.md'],
    words: /\bcards?\b(?=[\s\S]*\b(?:tilt\w*|hover\w*|perspective)\b)|\b(?:tilt\w*|hover\w*|perspective)\b[\s\S]*\bcards?\b/i,
    ext: [] },
  { name: 'metal and glitter foil', files: ['shader-recipes/card-metal-glitter.md'],
    words: /\b(?:gold\w*|silver|metal\w*|glitter\w*|sparkl\w*) (?:foil|leaf|letters?|text|title|card|frame)|\bcards?\b[^.?!\n]*\b(?:gold(?:en)?|silver|glitter\w*|sparkl\w*)\b/i,
    ext: [] },
  { name: 'card and panel transitions', files: ['shader-recipes/card-transitions.md'],
    words: look('card (?:dissolve|destruction|reveal|corruption)|cards?\\b[^.?!\\n]*\\b(?:burn(?:s|ing|t)?|dissolv\\w*|disintegrat\\w*|shatter\\w*|freez\\w*|crack\\w*)|(?:burn(?:s|ing)?|dissolv\\w*|disintegrat\\w*|shatter\\w*|freez\\w*)\\b[^.?!\\n]*\\bcards?', 'cards?\\b(?=[\\s\\S]*\\b(?:burn|dissolv|freez|frozen|crack|merg|summon|reveal|disintegrat))|(?:burn|dissolv|freez|frozen|crack|merg|summon|reveal|disintegrat)\\w*\\b[\\s\\S]*\\bcards?'),
    ext: [] },
  { name: 'sprite looks', files: ['shader-recipes/sprite-color.md', 'shader-recipes/sprite-outlines.md', 'shader-recipes/sprite-surface.md'],
    words: look('(?:hit|damage)[- ]?flash\\w*|(?:flash|blink)\\w* (?:white|red)|palette swap\\w*|colou?r schemes?|recolou?r\\w*|sprite (?:outlines?|glow|shadows?|dissolve|distortion|wobble|wind|trails?|reflections?|gradients?|palette)', 'sprites?|pixel[- ]?art|2d (?:characters?|enem\\w+|art|objects?)'),
    ext: [] },
  { name: 'sprite lighting', files: ['shader-recipes/sprite-lighting.md'],
    words: /\b(sprite (?:lighting|normal mapp?\w*|emission)|sprite custom lit)\b/i,
    ext: [] },
  { name: 'UI looks', files: ['shader-recipes/ui-controls.md', 'shader-recipes/ui-surfaces-text.md'],
    words: look('glassmorphism|frosted (?:panels?|ui|menus?|windows?)|(?:ui|button|menu|panel) (?:glow|shine|shimmer|dissolve|gradients?|blur|highlights?)|(?:ugui|ui|uitk|ui toolkit) rounded|filter shader graph|ui shader graph', 'buttons?|ui|hud|menus?|panels?'),
    ext: [] },
  { name: 'bars, cooldowns and loading rings', files: ['shader-recipes/ui-meters.md'],
    words: look('(?:round\\w*|curved|liquid|radial|segmented|circular) (?:health|mana|progress|xp|stamina|loading)? ?(?:bars?|rings?|meters?)|bars?\\b[^.?!\\n]*\\bround(?:ed)? (?:ends?|corners?)|(?:radial|circular) (?:cooldown|progress)|loading (?:spinners?|rings?|circles?)|cooldown (?:overlay|swipe|sweep|ring|effect)|delayed damage', '(?:health|mana|progress|xp|stamina|loading) ?bars?|cooldowns?'),
    ext: [] },
  { name: 'text looks', files: ['shader-recipes/text-effects.md'],
    words: look('(?:text|title|letters?|logo|damage numbers?) (?:glow|outlines?|shine|shimmer|gradients?|shadow|dissolve|effects?)|textmeshpro effects?|(?:glowing|neon|metallic|shiny) (?:text|title|letters?|logo)', '(?:title|menu|game|damage) (?:text|numbers?)|text|titles?|logos?|letters'),
    ext: [] },
  { name: 'metal and coated looks', files: ['shader-recipes/metals.md', 'shader-recipes/coated-materials.md'],
    words: look('brushed (?:metal|steel|aluminium|aluminum)|car paint|carbon fib(?:er|re)|(?:rust\\w*|anodized|painted|scratched|polished|worn) (?:metal|steel|iron|copper|armou?r)', 'metal\\w*|steel|iron|gold\\w*|silver|copper|bronze|chrome|titanium|alumin(?:i)?um|armou?r'),
    ext: [] },
  { name: 'glass, crystal and ice looks', files: ['shader-recipes/glass.md', 'shader-recipes/gems-ice.md'],
    words: look('(?:refractive|transparent|see[- ]through|frosted|stained|cracked|foggy) (?:glass|crystals?|ice|windows?)|gemstones?|refraction', 'glass|windows?|wind(?:shield|screen)s?|visors?|crystals?|gems?|diamonds?|rub(?:y|ies)|emeralds?|ice|icy|frozen'),
    ext: [] },
  { name: 'directional shine looks', files: ['shader-recipes/directional-highlights.md'],
    words: /\b(anisotrop\w*|brushed (?:metal|steel|alumini?um)|satin|velvet|silk\w*|hair (?:shine|highlights?))\b/i,
    ext: [] },
  { name: 'cloth and soft material looks', files: ['shader-recipes/cloth-leather.md', 'shader-recipes/dielectrics.md'],
    words: look('velvet|satin|(?:shiny|glossy|matte|soft) (?:plastic|rubber|cloth|leather)', 'cloth\\w*|fabric|silk|leather|denim|cloaks?|capes?|wax|plastic|rubber|porcelain|ceramic|jade'),
    ext: [] },
  { name: 'skin, eye, hair and fur looks', files: ['shader-recipes/skin-eyes-hair.md', 'shader-recipes/hair-fur.md'],
    words: look('subsurface scattering|(?:fur|hair) (?:shells?|cards?)|light (?:goes |shines |comes )?(?:under|through) (?:the |it|his|her|their )?(?:skin|ears?)?|skin (?:shading|tone)', 'skin|hair|eyes?|fur\\w*|beards?|ears?'),
    ext: [] },
  { name: 'stone and wood looks', files: ['shader-recipes/wood-stone.md'],
    words: look('(?:marble|wood grain|granite) texture', 'marble|granite|stones?|rocks?|wood\\w*'),
    ext: [] },
  { name: 'ground and masonry looks', files: ['shader-recipes/ground-masonry.md'],
    words: look('(?:brick|cobblestone|asphalt|concrete|mud|sand) (?:texture|material|walls?)', 'bricks?|concrete|asphalt|cobble\\w*|mud\\w*|sand\\w*|roads?|walls?|dirt'),
    ext: [] },
  { name: 'terrain and weather looks', files: ['shader-recipes/terrain-weather.md'],
    words: look('(?:snow|moss|sand|mud|puddles?|dust|frost) (?:on|over|cover\\w*|build\\w*|accumul\\w*|layer)|(?:snow|moss|sand|mud|dust|frost)[- ]cover\\w*|rain (?:drops?|puddles?|ripples?)|wet (?:roads?|ground|streets?|surfaces?)', 'snow\\w*|moss\\w*|puddles?|rain\\w*|terrain|ground'),
    ext: [] },
  { name: 'water looks', files: ['shader-recipes/water.md', 'shader-techniques/reflection-refraction.md'],
    words: look('(?:shore\\w*|wave|sea|water) foam|foam\\b[^.?!\\n]*\\b(?:shore\\w*|water|waves?|coast)|(?:styli[sz]ed|realistic|cartoon\\w*|toon) (?:water|lake|river|ocean|sea)|waterfalls?(?! (?:charts?|models?|diagrams?|plans?|process))|water surfaces?|heat haze', 'water|lakes?|rivers?|oceans?|sea|ponds?|waves?|foam'),
    ext: [] },
  { name: 'liquid and lava looks', files: ['shader-recipes/liquids.md'],
    words: look('lava|liquid (?:containers?|in|inside)|flowing liquids?|slosh\\w*|goo', 'liquids?|potions?|slimes?|acid|magma|oil|honey|blood'),
    ext: [] },
  { name: 'underwater looks', files: ['shader-recipes/underwater-caustics.md'],
    words: /\b(caustics|underwater)\b/i,
    ext: [] },
  { name: 'plant looks', files: ['shader-recipes/vegetation.md', 'shader-techniques/vertex-deformation.md'],
    words: look('(?:grass|leaves|foliage|trees?|plants?|flowers?|bush\\w*|flags?|crops?)\\b[^.?!\\n]*\\b(?:sway\\w*|wind|bend\\w*|wav(?:e|es|ing)|mov(?:e|es|ing) (?:aside|away))|(?:sway\\w*|bend\\w*|wind)\\b[^.?!\\n]*\\b(?:grass|leaves|foliage|trees?|plants?|flowers?|flags?)|interactive grass|vertex (?:animation|displacement)|wind sway|flag wave', 'grass|leaves|foliage|trees?|bush(?:es)?|plants?|flowers?|vines?'),
    ext: [] },
  { name: 'sky looks', files: ['shader-recipes/sky-atmosphere.md'],
    words: look('procedural sk(?:y|ies)|sky ?box\\w*|aurora|northern lights|starry|night sky|moving clouds|day (?:to|and|[/-]) ?night|sunsets?|volumetric fog', 'sk(?:y|ies)|clouds?|stars|nebula|fog'),
    ext: [] },
  { name: 'cartoon looks', files: ['shader-recipes/toon.md', 'shader-recipes/illustration.md'],
    words: look('toon|cel[- ]?(?:shad\\w*|animated)|two[- ]tone|anime|cartoon\\w*|comic[- ]?(?:book)?|hand[- ](?:drawn|painted)|water ?colou?r|half ?tone|sketch(?:y|ed)?|borderlands|ghibli', 'pencil|oil paint\\w*|ink(?:ed)?'),
    ext: [] },
  { name: 'outlines and highlights', files: ['shader-recipes/outlines-selection.md'],
    words: look('outlin(?:es?|ed|ing) (?:on|around|for|to) (?!the (?:quest|design|plan|document|feature))|(?:an?|the) (?:\\w+ ){0,2}outline(?! (?:of|for) )|(?:borders?|lines?) around (?:the |all )?(?:characters?|enem\\w+|objects?|units?|sprites?|models?|items?)|(?:object|selection|character|enemy|black|white|red|ink|thick|thin|inverted[- ]hull|screen[- ]space) (?:ink )?(?:outlines?|lines around)|edge detection|silhouettes?|x-?ray|see[- ]through walls?', 'highlight\\w*|hover\\w*|select(?:ed|ion|able)?'),
    ext: [] },
  { name: 'energy and shield looks', files: ['shader-recipes/energy.md'],
    words: look('(?:energy|bubble|magic\\w*|force|plasma) (?:shields?|fields?|barriers?|domes?)|force ?fields?|shield impacts?|(?:glow\\w*|animated|enchanted|flaming|magic\\w*) (?:swords?|weapons?|blades?|axes?)', 'shields?|barriers?|swords?|weapons?|blades?|energy|electric\\w*'),
    ext: [] },
  { name: 'portal and rune looks', files: ['shader-recipes/portals-runes.md'],
    words: look('(?:swirl\\w*|magic\\w*|animated|glow\\w*) (?:portals?|gateways?|vortex|runes?|circles?|symbols?)|magic(?:al)? circles?|summon\\w* circles?|vortex', 'portals?|gateways?|runes?|sigils?|teleport\\w*'),
    ext: [] },
  { name: 'spell looks', files: ['shader-recipes/magic-spells.md'],
    words: look('fire ?balls?|(?:magic\\w*|energy|plasma|glow\\w*) (?:orbs?|balls?|spheres?)|(?:heal\\w*|poison|ice|frost|arcane|holy) (?:auras?|spells?|magic|effects?)|teleport(?:ation)? effects?', 'spells?|auras?|orbs?|teleport\\w*|heal(?:s|ing)?'),
    ext: [] },
  { name: 'beam looks', files: ['shader-recipes/beams-cosmic.md'],
    words: look('laser beams?|lightning (?:bolts?|effects?|arcs?)|engine (?:flames?|exhaust|glow)|thrusters?|plasma', 'lasers?|beams?|lightning'),
    ext: [] },
  { name: 'space looks', files: ['shader-recipes/space-scenes.md'],
    words: look('galax(?:y|ies)|nebulas?|nebulae|star ?fields?|planet (?:surface|atmosphere|rings?)|gas giants?', 'planets?|stars|moons?|space'),
    ext: [] },
  { name: 'black hole and warp looks', files: ['shader-recipes/black-hole-warp.md'],
    words: /\b(black holes?|worm ?holes?|warp (?:speed|drive|effects?|jump)|hyper ?space)\b/i,
    ext: [] },
  { name: 'dissolve and burn looks', files: ['shader-recipes/dissolve-burning.md', 'shader-techniques/erosion.md'],
    words: look('dissolv\\w*|disintegrat\\w*|burn(?:s|ing|ed|t)? (?:away|up|edges?)|turn\\w* (?:in)?to (?:ash\\w*|dust)|fad\\w* (?:away|out|in)\\b[^.?!\\n]*\\b(?:noise|particles|ash|dust|spark\\w*)', 'burn\\w*|ash\\w*|corrupt\\w*'),
    ext: [] },
  { name: 'hologram and cloak looks', files: ['shader-recipes/hologram-cloak.md'],
    words: look('holograms?|holographic (?!(?:trading )?cards?)\\w+|(?:invisib\\w*|cloak(?:ing|ed)?|camouflage|stealth)\\b[^.?!\\n]*\\b(?:effects?|shimmer\\w*|distort\\w*|look|like|predator)|predator|wireframe (?:look|effect|shader)', 'invisib\\w*|ghosts?|cloak(?:ing|ed)|camouflage|stealth|wireframe|scan ?lines?'),
    ext: [] },
  { name: 'fire and smoke looks', files: ['shader-recipes/fire-smoke.md'],
    words: look('styli[sz]ed (?:fire|smoke|flames?|explosions?)|(?:dragon|flame) breath|(?:torch|candle|camp ?fire) (?:flames?|fire)', 'fire|flames?|smok\\w*|torch\\w*|embers?|candles?|explosions?|steam|breath'),
    ext: [] },
  { name: 'soft contact with the scene', files: ['shader-techniques/depth.md'],
    words: /\b(soft particles?|depth fade|(?:smoke|fog|dust|particles?|effect)\b[^.?!\n]*\b(?:hard (?:lines?|edges?)|cut(?:s|ting)? (?:off|through)|clip(?:s|ping)?))\b/i,
    ext: [] },
  { name: 'trail and shockwave looks', files: ['shader-recipes/particle-trails.md'],
    words: look('soft particles?|shock ?waves?|(?:sword|weapon) (?:trails?|slash\\w*)|heat haze|(?:ground|magic) cracks?', 'trails?|sparks?|slash\\w*|swoosh\\w*'),
    ext: [] },
  { name: 'retro looks', files: ['shader-recipes/retro.md'],
    words: look('ps1|psx|playstation ?1?|n64|low[- ]?poly (?:look|style)|dither\\w*|wobbly (?:textures?|vert\\w*)|affine|pixelat\\w*|8[- ]?bit (?:look|style)|game ?boy', 'retro|old[- ]school|90s'),
    ext: [] },
  { name: 'full-screen looks', files: ['shader-authoring/fullscreen.md', 'shader-recipes/fullscreen-stylization.md'],
    words: look('crt|vhs|night vision|thermal (?:vision|view)|scan ?lines?|speed ?lines|(?:whole|full|entire)[- ]?screen (?:effects?|looks?|filters?|distortion|stylization)|(?:edges? of the screen|screen edges?|screen)\\b[^.?!\\n]*\\b(?:red|damage\\w*|hurt|blood\\w*|distort\\w*|sketch\\w*|frost\\w*|freez\\w*)|on (?:the )?(?:whole |entire )?screen', 'whole screen|full ?screen|camera view'),
    ext: [] },
  { name: 'procedural patterns and simulated textures', files: ['shader-recipes/procedural-scenes.md', 'shader-techniques/patterns.md', 'shader-techniques/noise.md'],
    words: look('procedural (?:textures?|patterns?|grids?|materials?)|(?:hex(?:agon)?\\w*|checker\\w*|voronoi|honeycomb|truchet|grid) patterns?|voronoi|perlin noise|gradient noise|simplex noise|curl noise|domain warping|fractals?|mandelbrot|infinite grid', 'patterns?|stripes?|hexagons?|checker\\w*|noise'),
    ext: [] },
  { name: 'compute textures and simulations', files: ['shader-authoring/compute.md', 'shader-recipes/compute-simulations.md'],
    words: /\b(compute (?:texture|simulation)|textures?\b[^.?!\n]*\b(?:on the gpu|compute)|compute shader[^.?!\n]*\b(?:texture|simulation)|reaction[- ]diffusion|(?:water|interactive) ripples?)\b/i,
    ext: [] },
  { name: 'surface techniques', files: ['shader-techniques/fresnel-matcap.md', 'shader-techniques/flow.md'],
    words: /\b(fresnel|rim light\w*|matcap|flow ?maps?|two[- ]phase flow|uv (?:distortion|advection))\b/i,
    ext: [] },
  { name: 'URP renderer features', files: ['shaders-urp-features.md'],
    words: /\b(renderer features?|full ?screen (?:pass|shader|effect)s?|render objects|stencil|x-?ray|silhouettes?|see[- ]through walls?|render ?graph|scriptablerenderpass|custom post[- ]?(?:process(?:ing)?|effects?))\b/i,
    ext: [] },
  { name: 'decals and materials', files: ['shaders-decals-materials.md'],
    words: /\b(decals?|decal projector|bullet holes?|footprints?|material variants?|material instances?|materialpropertyblock|sharedmaterial|renderer\.material)\b/i,
    ext: ['.mat'] },
  { name: 'lighting setup', files: ['lighting-setup.md'],
    words: /\b(lighting|lightmap\w*|bake(?:d)? (?:the )?light\w*|mixed lighting|shadowmask|ambient light\w*|environment lighting|skybox|shadow (?:cascades?|distance))\b/i,
    ext: ['.lighting'] },
  { name: 'probes and Rendering Layers', files: ['lighting-probes-gi.md'],
    words: /\b(light probes?|probe volumes?|apv|lighting scenarios?|day[- ]night|light leaks?|reflection probes?|box projection|rendering layers?|global illumination|gi)\b/i,
    ext: [] },
  // One area for every look and screen effect: the indexes let the agent pick the pages, single styles here would miss most requests.
  { name: 'looks, grading and screen effects (pick pages from the indexes)', packages: ['com.unity.render-pipelines.universal'],
    files: ['post-processing-recipes/INDEX.md', 'post-processing-authoring/INDEX.md', 'post-processing-grading.md'],
    words: LOOK_REQUEST,
    ext: [] },
  { name: 'camera stacking and captures', files: ['cameras-stacking-capture.md'],
    words: /\b(camera stack\w*|overlay cameras?|base camera|first[- ]person hands|weapon camera|viewmodel|screenshots?|screen grabs?|photo mode|submitrenderrequest|render textures?)\b/i,
    ext: ['.rendertexture'] },
  // The three indexes let the agent pick the pages; naming single effects here would miss most requests.
  { name: 'creating visual effects (pick pages from the indexes)', packages: ['com.unity.visualeffectgraph'],
    files: ['vfx-authoring.md', 'particle-recipes/INDEX.md', 'particle-techniques/INDEX.md', 'particle-authoring/INDEX.md'],
    words: EFFECT_REQUEST,
    ext: ['.vfx', '.vfxoperator', '.vfxblock'] },
  { name: 'VFX from gameplay and URP', files: ['vfx-gameplay-urp.md'],
    words: /\b(sendevent|vfxeventattribute|event binders?|property binders?|output events?|play (?:an? |the )?(?:vfx|effect|particles?)|six[- ]way|onparticlecollision)\b/i,
    ext: [] },
  { name: '2D art pipeline', files: ['2d/2d-art-pipeline.md'], packages: ['com.unity.2d.sprite', 'com.unity.2d.psdimporter', 'com.unity.2d.aseprite'],
    words: /\b(sprites?|sprite (?:editor|atlas|import)|psd importer|psb|aseprite|pixels per unit|ppu|sorting layers?|sorting groups?|2d renderer|pixel perfect|sprite masks?|pixel art)\b/i,
    ext: ['.spriteatlas', '.spriteatlasv2', '.psb', '.aseprite', '.ase'] },
  { name: '2D tilemaps and Sprite Shape', files: ['2d/2d-tilemaps-sprite-shape.md'], packages: ['com.unity.2d.tilemap', 'com.unity.2d.tilemap.extras', 'com.unity.2d.spriteshape'],
    words: /\b(tilemaps?|tile palettes?|rule tiles?|autotile|isometric tilemap|settile|tile seams?|texture bleeding|sprite shape)\b/i,
    ext: [] },
  { name: '2D animation and lights', files: ['2d/2d-animation-lights.md'], packages: ['com.unity.2d.animation'],
    words: /\b(2d animation|skinning editor|2d ik|sprite swap|sprite library|sprite resolver|2d lights?|light 2d|freeform lights?|shadow caster 2d|normal maps? for sprites)\b/i,
    ext: [] },
  { name: 'XR setup', files: ['platforms/xr-setup.md'], packages: ['com.unity.xr.management', 'com.unity.xr.openxr'],
    words: /\b(xr|vr|virtual reality|mixed reality|openxr|meta quest|visionos|polyspatial|passthrough|xr origin|xr device simulator)\b/i,
    ext: [] },
  { name: 'XR interaction', files: ['platforms/xr-interaction.md'], packages: ['com.unity.xr.interaction.toolkit'],
    words: /\b(xr interaction toolkit|xri|teleport\w*|snap turn|continuous move|tunneling vignette|grab interactables?|socket interactors?|poke interact\w*|gaze interact\w*|xr ui)\b/i,
    ext: [] },
  { name: 'level design process', files: ['level-design-process.md'],
    words: /\b(level design|level layout|blockout|block out|greybox\w*|graybox\w*|whitebox\w*|gym scenes?|metrics page|3cs|paper design|critical path|golden path|signposting|sightlines?|soft[- ]?locks?|playtest\w*)\b/i,
    ext: [] },
  { name: 'level tools', files: ['level-tools.md'], packages: ['com.unity.probuilder', 'com.unity.splines'],
    words: /\b(probuilder|polybrush|splines?|splineinstantiate|splineextrude|starter assets)\b/i,
    ext: [] },
  { name: 'terrain', files: ['level-terrain.md'], packages: ['com.unity.terrain-tools'],
    words: /\b(terrains?|terrain tools|heightmaps?|grass|detail meshes|speedtree)\b/i,
    ext: ['.terrainlayer', '.brush'] },
  { name: 'NPC navigation', files: ['npc-navigation.md'], packages: ['com.unity.ai.navigation'],
    words: /\b(nav ?mesh\w*|navmeshagent|navmeshsurface|navmeshlink|navmeshobstacle|ai navigation|pathfinding|path finding|off[- ]mesh links?|setdestination)\b/i,
    ext: [] },
  { name: 'Input System', files: ['input-system.md'], packages: ['com.unity.inputsystem'],
    words: /\b(input system|input actions?|inputactions|action maps?|playerinput|inputactionreference|control schemes?|input manager|getaxis|rebind\w*|binding overrides)\b/i,
    ext: ['.inputactions'] },
  { name: 'game feel', files: ['game-feel.md'],
    words: /\b(game feel|juice|juicy|microinteractions?|screen ?shake|camera shake|hit ?stop|impulse source|easing|designer levers?|tuning values?)\b/i,
    ext: [] },
  { name: 'custom Inspectors and drawers', files: ['editor-tooling.md'],
    words: /\b(custom inspectors?|createinspectorgui|property drawers?|createpropertygui|propertyattribute|editor asmdef|helpurl|contextmenuitem|serializedobject|propertyfield)\b/i,
    ext: [] },
  { name: 'editor windows, menus and gizmos', files: ['editor-tooling-windows-gizmos.md'],
    words: /\b(editor ?windows?|menuitem|context menus?|ondrawgizmos\w*|drawgizmo|gizmos?|handles\.\w+|onscenegui|gizmo icons?|editoronly|editor cheats?|editorprefs|editor tools?)\b/i,
    ext: [] },
  { name: 'asset pipeline and prefabs', files: ['asset-pipeline-prefabs.md'],
    words: /\b(preset manager|import presets?|default presets?|assetpostprocessor|onpreprocess\w*|onpostprocess\w*|import settings|prefab variants?|nested prefabs?|prefab overrides?|trim sheets?)\b/i,
    ext: ['.preset'] },
  { name: 'Build Profiles', files: ['build-profiles.md'],
    words: /\b(build profiles?|build settings|scripting defines?|dedicated server build|server build|unity_server|headless build|buildpipeline|buildplayerwithprofileoptions|batchmode build|ci build)\b/i,
    ext: [] },
  { name: 'editor productivity', files: ['editor-productivity.md'],
    words: /\b(shortcuts manager|keyboard shortcuts?|unity search|quick search|query builder|lock(?:ed)? inspector|focused inspector|scene visibility|pickability|isolation view|selection sets?|play ?mode tint)\b/i,
    ext: [] },
  { name: 'debugging and testing', files: ['debugging-testing.md'],
    words: /\b(debug\.break|debug\.assert|debug\.drawray|debug\.drawline|physics debugger|attach (?:the )?debugger|breakpoints?|test runner|unity test framework|edit ?mode tests?|play ?mode tests?|unitytest)\b/i,
    ext: [] },
  // Performance topics for the same work: opened by narrower words so a request gets only the rules it needs.
  { name: 'many-light budgets', files: ['lighting/many-lights.md', 'lighting/many-light-scenes.md'],
    words: /\b((?:hundreds|thousands|many|lots) of (?:dynamic |realtime )?lights?|many[- ]light|light pooling|shadow budgets?|illuminated shelves|carrying lights|large indoor environments?|\d{2,} (?:\w+ )?(?:lights|lamps|torches|lanterns))\b/i, ext: [] },
  { name: 'lighting path cost', files: ['lighting/rendering-path-selection.md', 'lighting/light-assignment.md'],
    words: /\b(lighting architecture|light assignment|light culling|forward\+ overhead|(?:choose|choosing|compare|versus|vs) (?:a )?(?:forward|deferred)|(?:forward|deferred)\+? (?:versus|vs|cost|overhead)|light overlap|per[- ]camera light limits?|how many lights|(?:forward|deferred)\+? or (?:forward|deferred)|rendering paths?)\b|\blights\b[^.?!\n]{0,120}\b(?:flicker|pop|disappear|vanish|missing)\w*[^.?!\n]{0,120}\b(?:camera|forward|deferred)\b/i, ext: [] },
  { name: 'shadow atlas allocation', files: ['lighting/shadow-atlas.md'],
    words: /\b(shadow atlas|shadow (?:atlas )?fragmentation|shadow resolution (?:reductions?|drops?)|(?:point light|point) (?:(?:has|have) )?(?:such )?expensive shadows?)\b/i, ext: [] },
  { name: 'shadow caster geometry', files: ['lighting/shadow-casters.md'],
    words: /\b(shadow prox(?:y|ies)|shadow lod|shadow caster draw calls|skinned (?:mesh )?shadows?|terrain shadows?|(?:reduce|reducing) shadow costs?|point[- ]light shadows?|(?:too many|fewer|reduce) shadow casters?)\b/i, ext: [] },
  { name: 'shadow stability', files: ['lighting/shadow-cascades.md', 'lighting/shadow-bias-precision.md'],
    words: /\b(stabili[sz]\w* (?:distant )?(?:directional )?shadows?|shadow (?:stability|shimmer\w*|bias|pancaking)|texel snapping|cascade split distribution|sdsm)\b/i, ext: [] },
  { name: 'shadow filtering', files: ['lighting/shadow-filtering-pcf.md', 'lighting/shadow-filtering-pcss.md'],
    words: /\b(pcss|contact[- ]hardening|penumbra|blocker search|shadow filtering|pcf (?:shadows?|filter\w*|kernels?|samples?)|shadows?[^.?!\n]{0,120} pcf|soft shadows?)\b|\bshadows\b[^.?!\n]{0,120}\b(?:sharp\b[^.?!\n]{0,120}\bsoft|soft\w*\b[^.?!\n]{0,120}\bsharp)/i, ext: [] },
  { name: 'moment shadow research', files: ['lighting/shadow-filtering-moments.md'],
    words: /\b(variance shadow maps?|exponential (?:variance )?shadow maps?|moment shadow maps?|evsm)\b/i, ext: [] },
  { name: 'shadow cache research', files: ['lighting/shadow-caching.md', 'lighting/shadow-architectures.md'],
    words: /\b(shadow cach\w*|cached (?:static )?shadows?|partial shadow|shadow update schedul\w*|virtual shadow maps?|irregular z[- ]buffer shadows?)\b/i, ext: [] },
  { name: 'screen/contact shadow cost', files: ['lighting/shadow-temporal-contact.md'],
    words: /\b(screen[- ]space shadows?|contact shadows?|temporal shadow filter\w*)\b/i, ext: [] },
  { name: 'cheaper light cues', files: ['lighting/lighting-approximations.md', 'lighting/approximation-cues.md'],
    words: /\b((?:replace|replacing) (?:this |a |an )?(?:dynamic |realtime )?light|cheaper (?:lighting|light|technique|than (?:this |a |the )?(?:realtime |dynamic )?(?:light|lamp))|lighting approximations?|blob shadows?|fake bounce|matcap lighting)\b/i, ext: [] },
  { name: 'lighting residency and updates', files: ['lighting/probe-performance.md'],
    words: /\b((?:optimi[sz]\w*|cost|performance).*day[\/-]night|apv streaming|gi memory pressure|probe (?:density|streaming|invalidation)|runtime probe updates?|sun moves[^.?!\n]{0,120}slow)\b/i, ext: [] },
  { name: 'reflection scheduling', files: ['lighting/reflection-performance.md'],
    words: /\b(reflection (?:probe )?(?:updat\w*|schedul\w*|performance|cost)|expensive reflections?|reflection probes?[^.?!\n]{0,120}(?:stutter\w*|slow\w*|lag\w*|spikes?|fps|frame ?(?:rate|drop)s?))\b/i, ext: [] },
  { name: 'lightmap memory cost', files: ['lighting/lightmap-memory.md', 'lighting/lightmap-bake-cost.md'],
    words: /\b(lightmap (?:memory|allocation|atlas efficiency|streaming)|uv chart packing|baking memory|lightmaps?[^.?!\n]{0,120}memory)\b/i, ext: [] },
  { name: '2D lighting cost', files: ['2d/2d-lights-profiling.md'],
    words: /\b((?:reduce|optimi[sz]\w*|cost).*2d light(?:ing)?|2d light(?:ing)? (?:cost|performance|batches)|dynamic shadow geometry|tilemap shadows?|2d\b[^.?!\n]{0,120}\blights[^.?!\n]{0,120}(?:frame|fps|slow|lag|expensive|performance)|lights[^.?!\n]{0,120}\b2d\b[^.?!\n]{0,120}(?:frame|fps|slow|lag|expensive|performance)|(?:slow|fps|lag)[^.?!\n]{0,120}\b2d lights?)\b/i, ext: [] },
  { name: 'slow lights or shadows: what to change first', files: ['lighting/lighting-profiling.md'],
    words: new RegExp(`${SLOW_LIGHTS.source}|\\b(?:lighting (?:profil\\w*|bottleneck|diagnos\\w*)|shadow rendering dominating|excessive g[- ]buffer|forward\\+ overhead)\\b`, 'i'), ext: [] },
  { name: 'shadows that look wrong', files: ['lighting/shadow-atlas.md', 'lighting/shadow-bias-precision.md', 'lighting/shadow-cascades.md'],
    words: WRONG_SHADOWS, ext: [] },
  { name: 'custom many-light algorithms', files: ['lighting/many-light-algorithms.md'],
    words: /\b(restir|reservoir[- ]based direct lighting|stochastic light selection|tiled deferred shading|clustered shading algorithms?)\b/i, ext: [] },
  { name: 'custom GI algorithms', files: ['lighting/gi-algorithms.md'],
    words: /\b(ddgi|radiance cach\w*|voxel[- ]based gi|irradiance cach\w*|hybrid ray[- ]trac\w* gi)\b/i, ext: [] },
  { name: 'light baking', files: ['lighting-bake-backends.md'],
    words: /\b(light baker|progressive (?:gpu|cpu)|denois\w*|gi cache|bake times?|baking (?:is )?slow|bak(?:e|ing) (?:the )?(?:lights?|lighting|lightmaps?)[^.?!\n]{0,120}(?:hours|minutes|slow|long|forever)|(?:hours|long|forever) to bake)\b/i,
    ext: [] },
  { name: 'GI system and lightmap encoding', files: ['lighting/gi-systems-lightmap-formats.md', 'lighting/surface-cache-gi.md'],
    words: /\b(enlighten|realtime gi|surface cache|lightmap encoding|bc6h|rgbm|dlbm)\b/i,
    ext: [] },
  { name: 'shadow and probe cost', files: ['lighting/shadows-reflections-birp-lights.md'],
    words: /\b(shadow casters?|cast shadows|pixel light count|realtime reflection probes?|time slicing)\b/i,
    ext: [] },
  { name: 'particle jobs and VFX settings', files: ['vfx/particle-system-jobs-vfx-settings.md'],
    words: /\b(ijobparticlesystem|particle (?:system )?jobs?|getparticles|setparticles|max capacity|vfx (?:project )?settings)\b/i,
    ext: [] },
  { name: 'decals, lines and trails', files: ['vfx/decals-lines-trails.md'],
    words: /\b(decal projectors?|line ?renderers?|trail ?renderers?|trail effects?)\b/i,
    ext: [] },
  { name: '2D Renderer and atlases', files: ['2d/2d-renderer-asset-atlases.md'],
    words: /\b(2d renderer|renderer 2d|sprite atlas(?:es)?|atlas variants?|camera sorting layer texture)\b/i,
    ext: ['.spriteatlas', '.spriteatlasv2'] },
  { name: '2D tilemap and material tips', files: ['2d/2d-tilemap-material-tips.md'],
    words: /\b(limb solver|camera tiling|secondary textures?|sprite materials?)\b/i,
    ext: [] },
  { name: 'XR rendering performance', files: ['platforms/xr-urp-untethered.md', 'platforms/xr-urp-support-tps.md', 'platforms/xr-resolution-foveation.md'],
    words: /\b(meta quest|quest [23]|quest pro|standalone vr|untethered|foveat\w*|spacewarp|renderviewportscale|eye tracking|xr performance)\b/i,
    ext: [] },
  { name: 'XR multiview and shaders', files: ['platforms/xr-multiview-tiles.md', 'platforms/xr-shaders.md'],
    words: /\b(multiview|single pass instanced|render regions?|memoryless|stereo (?:shaders?|rendering)|unity_stereoeyeindex)\b/i,
    ext: [] },
  { name: 'Android', files: ['platforms/android-runtime.md', 'platforms/android-startup-jni.md', 'platforms/android-graphics.md', 'platforms/mobile-build-size.md'],
    words: /\b(android|google play|aab|apk|play asset delivery)\b/i,
    ext: [] },
  { name: 'iOS build size', files: ['platforms/mobile-build-size.md'],
    words: /\b(ios|xcode|app slicing|on-demand resources)\b/i,
    ext: [] },
  { name: 'Web', files: ['platforms/web-memory-loading.md', 'platforms/web-assets-media.md'],
    words: /\b(webgl|webgpu|web builds?|browser builds?|web platform)\b/i,
    ext: [] },
  { name: 'animation clip compression', files: ['animation/clip-compression-curves.md'],
    words: /\b(anim(?:ation)? compression|keyframe reduction|resample curves|optimal compression)\b/i,
    ext: [] },
  { name: 'skinned characters', files: ['animation/skinned-character-budget.md'],
    words: /\b(skinned ?mesh(?:es| ?renderers?)?|bone count|bone weights?|skin weights?|skinning)\b/i,
    ext: [] },
  { name: 'rigidbodies and colliders', files: ['physics/physics-rigidbody-modes.md', 'physics/physics-collider-choice.md'],
    words: /\b(rigidbod(?:y|ies)|colliders?|continuous collision|ccd|tunnel\w*|physics materials?)\b/i,
    ext: ['.physicmaterial', '.physicsmaterial2d'] },
  { name: 'physics stepping', files: ['physics/physics-stepping-diagnosis.md'],
    words: /\b(fixed ?(?:delta ?)?time ?step|fixeddeltatime|physics\.simulate|simulation mode|physics settings|maximum allowed timestep)\b/i,
    ext: [] },
  { name: 'audio', files: ['audio/audio.md', 'audio/audio-profiler-memory.md'],
    words: /\b(audio ?clips?|audio ?sources?|audio ?mixers?|sounds?|sfx|music|voices|load type)\b/i,
    ext: ['.wav', '.ogg', '.mp3', '.aif', '.aiff', '.mixer'] },
  { name: 'LOD', files: ['rendering-engine/lod-mesh-lod-lod-group.md'],
    words: /\b(lods?|lod ?groups?|mesh lod|level of detail)\b/i,
    ext: [] },
  { name: 'URP asset settings', files: ['rendering-engine/urp-settings-checklist.md'],
    words: /\b(urp (?:asset|settings)|pipeline asset|universal render pipeline asset|render scale)\b/i,
    ext: [] },
  { name: 'post-processing performance', files: ['post-processing/postfx-review-checklist.md', 'post-processing/postfx-architecture.md'],
    words: /^(?=[\s\S]*\b(performance|optimi[sz]\w*|cost\w*|efficient|slow(?:er|ly)?|lags?|laggy|stutters?|fps|frame ?(?:rates?|times?|drops?)|heavy|faster|gpu time|bandwidth|formats?|expensive|cheap(?:er)?|profil(?:ing|ers?)|unexpected|ghosting)\b)[\s\S]*\b(post[- ]?process\w*|bloom|blur\w*|full[- ]?screen (?:pass|shader|effect)s?|uber ?post|copy ?colou?r|intermediate (?:textures?|formats?|targets?)|hdr (?:intermediates?|formats?|targets?)|(?:extra|additional|unexpected) (?:passes|blits?|copies)|(?:expensive|costly|cheaper) (?:visual |screen |full[- ]?screen )?effects?|ghosting|taa|temporal (?:aa|anti-?aliasing|effects?)|fxaa|smaa|depth of field|bokeh|chromatic aberration|film grain|tone ?mapping|downsampl\w*|upsampl\w*)\b/i,
    ext: [] },
  { name: 'tile-based GPU features', files: ['rendering-engine/urp-tile-vrs-depth-fetch.md'],
    words: /\b(variable rate shading|vrs|tile-only|framebuffer fetch|depth fetch|input attachments?)\b/i,
    ext: [] },
  { name: 'batching and draw calls', files: ['rendering-engine/draw-call-method-choice.md', 'rendering-engine/gpu-resident-drawer-conditions.md'],
    words: /\b(srp batcher|gpu instancing|draw calls?|batching|gpu resident drawer|setpass)\b/i,
    ext: [] },
  { name: 'mesh compression and upload', files: ['rendering-engine/mesh-compression-async-upload.md'],
    words: /\b(mesh compression|vertex compression|async upload\w*)\b/i,
    ext: [] },
  { name: 'GPU bottlenecks and profiling', files: ['rendering-engine/render-bottleneck-causes.md', 'measurement/rendering-profiler-gpu-tools.md'],
    words: /\b(gpu[- ]bound|fill ?rate|overdraw|frame debugger|renderdoc|gpu profil\w*|ondemandrendering)\b/i,
    ext: [] },
  { name: 'frame timing', files: ['measurement/frame-timing-manager.md'],
    words: /\b(frametimingmanager|frame timing|gpu frame time|profilerrecorder)\b/i,
    ext: [] },
  { name: 'UI Toolkit', files: ['ui/ui-toolkit.md', 'ui/ui-toolkit-runtime-atlas-profiling.md'], packages: ['com.unity.modules.uielements'],
    words: /\b(ui toolkit|uxml|uss|visualelements?|panel settings)\b/i,
    ext: ['.uxml', '.uss', '.tss'] },
  { name: 'UI Toolkit hiding and pooling', files: ['ui/ui-toolkit-hiding-pooling.md'],
    words: /\b(display ?: ?none|visibility ?: ?hidden|listview|element pool\w*)\b/i,
    ext: [] },
  { name: 'multiplayer game type', files: ['networking/unity-multiplayer-game-types.md'],
    words: /\b(multiplayer|netcode|co-?op|turn[- ]based|dedicated servers?|unity transport|multiplayer center)\b/i,
    ext: [] },
  { name: 'XR hands and eyes', files: ['platforms/xr-hands-eyes-input.md'],
    words: /\b(hand tracking|xr hands|eye gaze|gaze (?:input|interactor)|look and pinch|meta xr simulator)\b/i,
    ext: [] },
  { name: 'Meta VR Glasses', files: ['platforms/xr-meta-vr-glasses.md'],
    words: /\b(meta vr glasses|quad views|subsampled layout)\b/i,
    ext: [] },
  { name: 'visionOS', files: ['platforms/xr-visionos-polyspatial.md'],
    words: /\b(visionos|polyspatial|vision pro|volume cameras?)\b/i,
    ext: [] },
  { name: 'occlusion culling', files: ['rendering-engine/baked-occlusion-culling.md'],
    words: /\b(occlusion culling|occluder static|occludee static|bake occlusion)\b/i,
    ext: [] },
  { name: 'Render Graph', files: ['rendering-engine/render-graph-principles.md'],
    words: /\b(recordrendergraph|texturehandle|addrasterrenderpass|render graph viewer|failed to merge)\b/i,
    ext: [] },
  { name: 'URP quality levels', files: ['rendering-engine/urp-quality-assets.md'],
    words: /\b(quality levels?|renderer list|render pipeline converter)\b/i,
    ext: [] },
  { name: 'overdraw and draw order', files: ['rendering-engine/overdraw-render-queue.md'],
    words: /\b(overdraw|render ?queue|transparency overdraw|sorting transparent\w*)\b/i,
    ext: [] },
  { name: 'geometry density', files: ['rendering-engine/geometry-density-textures.md'],
    words: /\b(poly(?:gon)? counts?|triangle counts?|micro-?triangles?|high-poly)\b/i,
    ext: [] },
  { name: 'shader compilation and variants', files: ['rendering-engine/shader-graph-compile-log.md'],
    words: /\b(shader compil\w*|copy shader|variant counts?|too many variants)\b/i,
    ext: [] },
  { name: 'VFX data assets and Custom HLSL', files: ['vfx/vfx-data-assets-hlsl.md'],
    words: /\b(point cache|pcache|vector fields?|custom hlsl|signed distance fields?|sdf bake\w*)\b/i,
    ext: ['.pcache', '.vf'] },
  { name: 'VFX Graph techniques', files: ['vfx-graph-techniques.md'],
    words: /\b(particle strips?|sample (?:skinned )?mesh|flipbooks?|six-way)\b/i,
    ext: [] },
  { name: 'compute particles and vertex animation', files: ['vfx/compute-particles-baked-vertex-animation.md'],
    words: /\b(rendermeshindirect|renderprimitives|compute ?buffers?|graphicsbuffer|vertex animation textures?|baked vertex animation|flocking|boids)\b/i,
    ext: ['.compute'] },
  { name: 'shader performance', files: ['shaders/shader-review-checklist.md', 'shaders/unity-shader-compatibility.md'],
    words: /\b(shader (?:performance|optimi[sz]\w*|cost|review)|optimi[sz]e (?:the |this |my )?shaders?|hlsl performance|half precision|min16float|fp16|register pressure|occupancy|shader model 6|use_dxc|dxc)\b/i,
    ext: ['.shader', '.hlsl', '.cginc', '.raytrace'] },
  { name: 'compute shaders', files: ['shaders/compute-dispatch.md', 'shaders/compute-sync-atomics.md'],
    words: /\b(compute shaders?|compute kernels?|numthreads|groupshared|thread ?groups?|dispatchindirect|wave (?:intrinsics?|ops?)|asyncgpureadback|interlocked\w*|prefix sums?|parallel (?:scan|reduction|sort)\w*)\b/i,
    ext: ['.compute'] },
  { name: 'Shader Graph performance', files: ['shaders/shader-graph-performance.md'],
    words: /\b(shader ?graph (?:performance|cost|optimi[sz]\w*)|branch node)\b/i,
    ext: ['.shadergraph', '.shadersubgraph'] },
  { name: 'ray-marching and noise shaders', files: ['shaders-raymarch-noise.md'],
    words: /\b(ray ?march\w*|volumetric clouds?|fbm|musgrave|shadertoy)\b/i,
    ext: [] },
  { name: 'Job System', files: ['jobs-burst-dots/job-rules-and-scaling.md'],
    words: /\b(ijob\w*|jobhandle|job system|nativearray|burstcompile)\b/i,
    ext: [] },
  { name: 'DOTS', files: ['jobs-burst-dots/dots-2022-lts-ecosystem.md'],
    words: /\b(unity dots|dots package|ecs|unity entities|entities graphics|subscenes?)\b/i,
    ext: [] },
  { name: 'data-oriented design', files: ['memory-layout/data-oriented-pipeline.md'],
    words: /\b(data[- ]oriented|structure of arrays|soa|cache misses?)\b/i,
    ext: [] },
  { name: 'code formatting', files: ['csharp-rules/style-formatting-declarations.md'],
    words: /\b(editorconfig|code style|formatting rules?|brace style)\b/i,
    ext: ['.editorconfig'] },
  { name: 'namespaces and event naming', files: ['csharp-rules/naming-namespaces-events.md'],
    words: /\b(namespaces?|naming conventions?|event naming)\b/i,
    ext: [] },
  { name: 'clean code', files: ['design/clean-code-habits.md'],
    words: /\b(refactor\w*|code smells?|clean code|tdd|test[- ]driven)\b/i,
    ext: [] },
  { name: 'Cysharp replacement libraries', files: ['zero-gc/library-selection-more.md'],
    words: /\b(messagepipe|event bus|pub\/?sub|event aggregator|observable ?collections?|observablelist|zlogger|structured logg\w*|log files?|master data|mastermemory|ulid|guids?|unique ids?|data compression|gzip|brotli|lz4|zstd|zstandard|nativememoryarray|streamreader|readline|http\/?2|grpc|unitgenerator|value objects?|strongly[- ]typed ids?)\b/i,
    ext: [] },
  // Package catalog groups: requests that look for an existing solution in these areas.
  { name: 'package catalog: services', files: ['packages/services.md'],
    words: /\b(log ?in|sign[- ]in|authentication|cloud save|remote config|leaderboards?|in-game economy|virtual currenc\w*|analytics|push notifications?|friends list|moderation|crash report\w*|user reporting)\b/i,
    ext: [] },
  { name: 'package catalog: monetization and mobile', files: ['packages/monetization-mobile.md'],
    words: /\b(ads|rewarded ads?|ad mediation|in-app purchases?|iap|local notifications?|mobile notifications?)\b/i,
    ext: [] },
  { name: 'package catalog: multiplayer', files: ['packages/multiplayer.md'],
    words: /\b(lobby|lobbies|relay|matchmak\w*|voice chat|vivox|multiplayer play mode|server build)\b/i,
    ext: [] },
  { name: 'package catalog: world and gameplay', files: ['packages/world-gameplay.md'],
    words: /\b(locali[sz]\w*|translations?|behaviou?r trees?|character controller|ml-agents|machine learning|neural network|visual scripting)\b/i,
    ext: [] },
  { name: 'package catalog: assets and delivery', files: ['packages/assets-delivery.md'],
    words: /\b(addressables?|asset ?bundles?|resources\.load|remote content|content delivery|play asset delivery|asset packs?|zip files?)\b/i,
    ext: [] },
  { name: 'package catalog: platforms and build', files: ['packages/platforms-build.md'],
    words: /\b(steam(?:works)?|xbox|gdk|achievements|linux builds?|embedded linux|web stripping)\b/i,
    ext: [] },
  { name: 'package catalog: editor and workflow', files: ['packages/editor-workflow.md'],
    words: /\b(jetbrains rider|rider ide|visual studio|vs ?code|editor coroutines?|unity version control|plastic scm)\b/i,
    ext: [] },
  { name: 'package catalog: profiling and testing', files: ['packages/profiling-testing.md'],
    words: /\b(memory profiler|profile analyzer|code coverage|performance tests?|logcat|device simulator|project auditor)\b/i,
    ext: [] },
  { name: 'package catalog: DOTS and device performance', files: ['packages/dots-performance.md'],
    words: /\b(adaptive performance|thermal throttl\w*|unity physics package|entities graphics)\b/i,
    ext: [] },
  { name: 'package catalog: XR', files: ['packages/xr.md'],
    words: /\b(openxr|arkit|arcore|ar foundation|xr interaction toolkit|xr plug-?in management|passthrough)\b/i,
    ext: [] },
  { name: 'package catalog: 2D', files: ['packages/2d.md'],
    words: /\b(aseprite|psd import\w*|pixel perfect)\b/i,
    ext: [] },
  { name: 'package catalog: rendering', files: ['packages/rendering.md'],
    words: /\b(hdrp|render pipeline choice|choose a render pipeline|post-?processing stack|denois\w*)\b/i,
    ext: [] },
  { name: 'package catalog: animation and cinematics', files: ['packages/animation-cinematics.md'],
    words: /\b(alembic|fbx export\w*|unity recorder)\b/i,
    ext: [] },
];

/**
 * Resolves an area file to its path: a bare name is an authoring topic, a path with a folder is relative to knowledge/.
 * @param {string} root The plugin root.
 * @param {string} file A file name from an area's `files`.
 * @returns {string} The path of the topic file below `root`.
 */
function topicPath(root, file) {
  return path.join(root, 'knowledge', file.includes('/') ? file : path.join('authoring', file));
}

/**
 * Returns the areas not yet announced in this session, and marks them announced.
 * Reads and rewrites the marker file `unity-perf-authoring-<session>` in the OS temp folder. Without a session id every
 * area counts as new and nothing is written; a failed write is ignored, so the areas are still announced.
 * @template {{name: string}} T
 * @param {T[]} areas The areas that matched; only their `name` is read.
 * @param {string|undefined} sessionId The hook's `session_id`.
 * @returns {T[]} The areas from `areas` not announced before in this session.
 */
function unannounced(areas, sessionId) {
  const session = String(sessionId ?? '').replace(/[^\w-]/g, '');
  if (!session) return areas;
  const marker = path.join(os.tmpdir(), `unity-perf-authoring-${session}`);
  let seen = [];
  try { seen = fs.readFileSync(marker, 'utf8').split('\n'); } catch { /* First announcement this session. */ }
  const fresh = areas.filter(a => !seen.includes(a.name));
  if (fresh.length) {
    try { fs.writeFileSync(marker, [...seen, ...fresh.map(a => a.name)].filter(Boolean).join('\n')); } catch { /* Still announce. */ }
  }
  return fresh;
}

/**
 * Returns the Unity package names an area covers: its own list plus every package its topic files name.
 * Reads the area's topic files; a missing topic is skipped.
 * @param {Area} area The area.
 * @param {string} root The plugin root.
 * @returns {Set<string>} The package names, such as `com.unity.timeline`.
 */
function areaPackages(area, root) {
  const names = new Set(area.packages || []);
  for (const f of area.files) {
    try { for (const m of fs.readFileSync(topicPath(root, f), 'utf8').matchAll(/com\.unity\.[\w.-]+/g)) names.add(m[0]); } catch { /* Missing topic: the validator reports it. */ }
  }
  return names;
}

/**
 * Builds the context line pointing to the topics of the given areas, plus the project's overrides for their packages.
 * Reads the areas' topic files ({@link areaPackages}) and the project's overrides file ({@link readOverrides}).
 * @param {Area[]} areas The areas to announce.
 * @param {string} root The plugin root.
 * @param {string|undefined} cwd The project folder; `process.cwd()` when empty.
 * @returns {string} The hook's `additionalContext` text.
 */
function message(areas, root, cwd) {
  const list = areas.map(a => `${a.name}: ${a.files.map(f => topicPath(root, f)).join(', ')}`).join('; ');
  const packages = new Set(areas.flatMap(a => [...areaPackages(a, root)]));
  const overrides = readOverrides(cwd).filter(r => r.pkg && packages.has(r.pkg));
  return `This task touches specific Unity areas. Before doing it, open only these topics (${list}); ` +
    `the topics they link (techniques, templates, performance) apply too. Leave other categories closed.` +
    (overrides.length ? ` Project overrides (${OVERRIDES_FILE}) win over these packages: ${overrides.map(describe).join('; ')}.` : '');
}

/** A request for new functionality: point once per session to the package catalog and the project's own choices. */
const NEW_FEATURE = /\b(add|implement|build|create|make|write|set up)\b[^.?!]{0,60}\b(system|feature|manager|tool|mechanic|support|module|service|pipeline)s?\b/i;

/**
 * Returns the one-line package hint for a new-feature request, or '' when the request is not one or was hinted already.
 * Marks the hint as sent in the session's marker file through {@link unannounced} and reads the project's overrides
 * file ({@link readOverrides}).
 * @param {string} prompt The user's request.
 * @param {string|undefined} sessionId The hook's `session_id`.
 * @param {string} root The plugin root.
 * @param {string|undefined} cwd The project folder; `process.cwd()` when empty.
 * @returns {string} The hint, or `''`.
 */
function featureHint(prompt, sessionId, root, cwd) {
  if (!NEW_FEATURE.test(prompt) || !unannounced([{ name: 'package catalog' }], sessionId).length) return '';
  const own = readOverrides(cwd);
  return `New functionality: before writing it, check the Unity package catalog (${path.join(root, 'knowledge', 'packages', 'INDEX.md')}) ` +
    `for a package that already covers it; open only the matching group. Suggest a missing package in one line; add it only after the user says yes.` +
    (own.length ? ` The project's own choices (${OVERRIDES_FILE}) win: ${own.map(describe).join('; ')}.` : '');
}

/** A request about the whole picture, also when it names an object. */
const WHOLE_PICTURE = new RegExp(`${SCREEN_EFFECT}|${PICTURE}\\b|\\bblur\\w* (?:the )?background\\b`, 'i');

/** Shader areas about the finished picture or shaders in general; every other one is about an object or a surface. */
const NOT_AN_OBJECT = ['shader creation', 'full-screen looks', 'retro looks', 'underwater looks'];

/**
 * The areas a request points to. Look pages and shader pages share everyday words, so a request that matches both
 * gets one side: the shader pages for an object or a surface, the look pages for the whole picture.
 * @param {string} prompt The user's request.
 * @returns {Area[]} The matching areas.
 */
function matchAreas(prompt) {
  let areas = AREAS.filter(a => a.words.test(prompt));
  // Slow torches and blocky shadows are lighting problems: no effect recipes, and no retro look unless a style is wanted.
  if (SLOW_LIGHTS.test(prompt) && !/\b(?:vfx|effects?|particles?|emitters?)\b/i.test(prompt)) areas = areas.filter(a => a.words !== EFFECT_REQUEST);
  if (WRONG_SHADOWS.test(prompt) && !/\b(?:style|stylized|retro|psx?1?|look like)\b/i.test(prompt)) areas = areas.filter(a => a.words !== LOOK_REQUEST && a.name !== 'retro looks');
  const looks = areas.filter(a => a.words === LOOK_REQUEST);
  const shader = areas.filter(a => a.files[0].startsWith('shader-'));
  if (!looks.length || !shader.length) return areas;
  const drop = WHOLE_PICTURE.test(prompt) || shader.every(a => NOT_AN_OBJECT.includes(a.name)) ? shader : looks;
  return areas.filter(a => !drop.includes(a));
}

module.exports = { AREAS, matchAreas, unannounced, message, topicPath, featureHint };
