"""Generate remaining English catalog seed SQL files."""
import uuid
import os

LANG_ID = "11111111-1111-1111-1111-111111111101"
OUT_DIR = os.path.join(os.path.dirname(__file__), "..", "LanguageApp.Desktop", "Infrastructure", "Data", "Scripts", "Catalogs")
PRONOUNS = ["I", "you", "he", "she", "it", "we", "they"]
TENSE = "present_simple"

def esc(s): return s.replace("'", "''")
def gid(): return str(uuid.uuid4())

def write_file(name, lines):
    os.makedirs(OUT_DIR, exist_ok=True)
    path = os.path.join(OUT_DIR, name)
    with open(path, "w", encoding="utf-8") as f:
        f.write("\n".join(lines) + "\n")
    print(f"{name}: {len(lines)} statements")

IRREGULAR = {
    "be": ("am", "are", "is", "is", "is", "are", "are"),
    "have": ("have", "have", "has", "has", "has", "have", "have"),
    "do": ("do", "do", "does", "does", "does", "do", "do"),
    "go": ("go", "go", "goes", "goes", "goes", "go", "go"),
    "say": ("say", "say", "says", "says", "says", "say", "say"),
    "get": ("get", "get", "gets", "gets", "gets", "get", "get"),
    "make": ("make", "make", "makes", "makes", "makes", "make", "make"),
    "know": ("know", "know", "knows", "knows", "knows", "know", "know"),
    "think": ("think", "think", "thinks", "thinks", "thinks", "think", "think"),
    "take": ("take", "take", "takes", "takes", "takes", "take", "take"),
    "see": ("see", "see", "sees", "sees", "sees", "see", "see"),
    "come": ("come", "come", "comes", "comes", "comes", "come", "come"),
    "want": ("want", "want", "wants", "wants", "wants", "want", "want"),
    "use": ("use", "use", "uses", "uses", "uses", "use", "use"),
    "find": ("find", "find", "finds", "finds", "finds", "find", "find"),
    "give": ("give", "give", "gives", "gives", "gives", "give", "give"),
    "tell": ("tell", "tell", "tells", "tells", "tells", "tell", "tell"),
    "work": ("work", "work", "works", "works", "works", "work", "work"),
    "call": ("call", "call", "calls", "calls", "calls", "call", "call"),
    "try": ("try", "try", "tries", "tries", "tries", "try", "try"),
    "ask": ("ask", "ask", "asks", "asks", "asks", "ask", "ask"),
    "need": ("need", "need", "needs", "needs", "needs", "need", "need"),
    "feel": ("feel", "feel", "feels", "feels", "feels", "feel", "feel"),
    "become": ("become", "become", "becomes", "becomes", "becomes", "become", "become"),
    "leave": ("leave", "leave", "leaves", "leaves", "leaves", "leave", "leave"),
    "put": ("put", "put", "puts", "puts", "puts", "put", "put"),
    "mean": ("mean", "mean", "means", "means", "means", "mean", "mean"),
    "keep": ("keep", "keep", "keeps", "keeps", "keeps", "keep", "keep"),
    "let": ("let", "let", "lets", "lets", "lets", "let", "let"),
    "begin": ("begin", "begin", "begins", "begins", "begins", "begin", "begin"),
    "seem": ("seem", "seem", "seems", "seems", "seems", "seem", "seem"),
    "help": ("help", "help", "helps", "helps", "helps", "help", "help"),
    "show": ("show", "show", "shows", "shows", "shows", "show", "show"),
    "hear": ("hear", "hear", "hears", "hears", "hears", "hear", "hear"),
    "play": ("play", "play", "plays", "plays", "plays", "play", "play"),
    "run": ("run", "run", "runs", "runs", "runs", "run", "run"),
    "move": ("move", "move", "moves", "moves", "moves", "move", "move"),
    "live": ("live", "live", "lives", "lives", "lives", "live", "live"),
    "believe": ("believe", "believe", "believes", "believes", "believes", "believe", "believe"),
    "bring": ("bring", "bring", "brings", "brings", "brings", "bring", "bring"),
    "happen": ("happen", "happen", "happens", "happens", "happens", "happen", "happen"),
    "write": ("write", "write", "writes", "writes", "writes", "write", "write"),
    "provide": ("provide", "provide", "provides", "provides", "provides", "provide", "provide"),
    "sit": ("sit", "sit", "sits", "sits", "sits", "sit", "sit"),
    "stand": ("stand", "stand", "stands", "stands", "stands", "stand", "stand"),
    "lose": ("lose", "lose", "loses", "loses", "loses", "lose", "lose"),
    "pay": ("pay", "pay", "pays", "pays", "pays", "pay", "pay"),
    "meet": ("meet", "meet", "meets", "meets", "meets", "meet", "meet"),
    "include": ("include", "include", "includes", "includes", "includes", "include", "include"),
    "continue": ("continue", "continue", "continues", "continues", "continues", "continue", "continue"),
    "set": ("set", "set", "sets", "sets", "sets", "set", "set"),
    "learn": ("learn", "learn", "learns", "learns", "learns", "learn", "learn"),
    "change": ("change", "change", "changes", "changes", "changes", "change", "change"),
    "lead": ("lead", "lead", "leads", "leads", "leads", "lead", "lead"),
    "understand": ("understand", "understand", "understands", "understands", "understands", "understand", "understand"),
    "watch": ("watch", "watch", "watches", "watches", "watches", "watch", "watch"),
    "follow": ("follow", "follow", "follows", "follows", "follows", "follow", "follow"),
    "stop": ("stop", "stop", "stops", "stops", "stops", "stop", "stop"),
    "create": ("create", "create", "creates", "creates", "creates", "create", "create"),
    "speak": ("speak", "speak", "speaks", "speaks", "speaks", "speak", "speak"),
    "read": ("read", "read", "reads", "reads", "reads", "read", "read"),
    "allow": ("allow", "allow", "allows", "allows", "allows", "allow", "allow"),
    "add": ("add", "add", "adds", "adds", "adds", "add", "add"),
    "spend": ("spend", "spend", "spends", "spends", "spends", "spend", "spend"),
    "grow": ("grow", "grow", "grows", "grows", "grows", "grow", "grow"),
    "open": ("open", "open", "opens", "opens", "opens", "open", "open"),
    "walk": ("walk", "walk", "walks", "walks", "walks", "walk", "walk"),
    "win": ("win", "win", "wins", "wins", "wins", "win", "win"),
    "offer": ("offer", "offer", "offers", "offers", "offers", "offer", "offer"),
    "remember": ("remember", "remember", "remembers", "remembers", "remembers", "remember", "remember"),
    "love": ("love", "love", "loves", "loves", "loves", "love", "love"),
    "consider": ("consider", "consider", "considers", "considers", "considers", "consider", "consider"),
    "appear": ("appear", "appear", "appears", "appears", "appears", "appear", "appear"),
    "buy": ("buy", "buy", "buys", "buys", "buys", "buy", "buy"),
    "wait": ("wait", "wait", "waits", "waits", "waits", "wait", "wait"),
    "serve": ("serve", "serve", "serves", "serves", "serves", "serve", "serve"),
    "die": ("die", "die", "dies", "dies", "dies", "die", "die"),
    "send": ("send", "send", "sends", "sends", "sends", "send", "send"),
    "build": ("build", "build", "builds", "builds", "builds", "build", "build"),
    "stay": ("stay", "stay", "stays", "stays", "stays", "stay", "stay"),
    "fall": ("fall", "fall", "falls", "falls", "falls", "fall", "fall"),
    "cut": ("cut", "cut", "cuts", "cuts", "cuts", "cut", "cut"),
    "reach": ("reach", "reach", "reaches", "reaches", "reaches", "reach", "reach"),
    "kill": ("kill", "kill", "kills", "kills", "kills", "kill", "kill"),
    "raise": ("raise", "raise", "raises", "raises", "raises", "raise", "raise"),
    "pass": ("pass", "pass", "passes", "passes", "passes", "pass", "pass"),
    "sell": ("sell", "sell", "sells", "sells", "sells", "sell", "sell"),
    "decide": ("decide", "decide", "decides", "decides", "decides", "decide", "decide"),
    "return": ("return", "return", "returns", "returns", "returns", "return", "return"),
    "explain": ("explain", "explain", "explains", "explains", "explains", "explain", "explain"),
    "develop": ("develop", "develop", "develops", "develops", "develops", "develop", "develop"),
    "carry": ("carry", "carry", "carries", "carries", "carries", "carry", "carry"),
    "break": ("break", "break", "breaks", "breaks", "breaks", "break", "break"),
    "receive": ("receive", "receive", "receives", "receives", "receives", "receive", "receive"),
    "agree": ("agree", "agree", "agrees", "agrees", "agrees", "agree", "agree"),
    "support": ("support", "support", "supports", "supports", "supports", "support", "support"),
    "hit": ("hit", "hit", "hits", "hits", "hits", "hit", "hit"),
    "produce": ("produce", "produce", "produces", "produces", "produces", "produce", "produce"),
    "eat": ("eat", "eat", "eats", "eats", "eats", "eat", "eat"),
    "cover": ("cover", "cover", "covers", "covers", "covers", "cover", "cover"),
    "catch": ("catch", "catch", "catches", "catches", "catches", "catch", "catch"),
    "draw": ("draw", "draw", "draws", "draws", "draws", "draw", "draw"),
    "choose": ("choose", "choose", "chooses", "chooses", "chooses", "choose", "choose"),
}

EXTRA_VERBS = [
    "accept", "achieve", "act", "adapt", "admire", "admit", "advise", "affect", "afford", "announce",
    "answer", "apologize", "apply", "argue", "arrive", "attack", "attend", "avoid", "bake", "base",
    "bathe", "beat", "behave", "belong", "bend", "bet", "bite", "bleed", "blow", "boil",
    "book", "borrow", "bounce", "bow", "breathe", "burn", "burst", "calculate", "cancel", "care",
    "cause", "celebrate", "challenge", "charge", "check", "cheer", "clap", "clean", "climb", "close",
    "collect", "combine", "comfort", "commit", "compare", "compete", "complain", "complete", "concern", "confirm",
    "connect", "consist", "contain", "contribute", "control", "cook", "copy", "correct", "cost", "cough",
    "count", "crash", "crawl", "cross", "cry", "dance", "deal", "debate", "decorate", "defend",
    "deliver", "demand", "deny", "depend", "describe", "deserve", "design", "destroy", "detect", "discuss",
    "dislike", "dismiss", "display", "divide", "doubt", "drag", "dream", "dress", "drink", "drive",
    "drop", "dry", "earn", "educate", "encourage", "enjoy", "enter", "escape", "establish", "estimate",
    "examine", "exercise", "exist", "expand", "expect", "experience", "express", "fail", "feed", "fight",
    "fill", "finish", "fit", "fix", "fly", "fold", "forget", "forgive", "freeze", "frighten",
]

def conjugate(verb):
    if verb in IRREGULAR:
        return IRREGULAR[verb]
    if verb.endswith(("s", "x", "z", "ch", "sh")):
        s = verb + "es"
    elif verb.endswith("y") and verb[-2] not in "aeiou":
        s = verb[:-1] + "ies"
    else:
        s = verb + "s"
    return (verb, verb, s, s, s, verb, verb)

def gen_verbs():
    verbs = list(dict.fromkeys(list(IRREGULAR.keys()) + EXTRA_VERBS))[:120]
    lines = []
    for v in verbs[:100]:
        vid = gid()
        lines.append(
            f"INSERT OR IGNORE INTO CatalogVerbs (Id, LanguageId, Infinitive, Translation, Notes) "
            f"VALUES ('{vid}', '{LANG_ID}', '{esc(v)}', NULL, NULL);"
        )
        forms = conjugate(v)
        for pronoun, form in zip(PRONOUNS, forms):
            lines.append(
                f"INSERT OR IGNORE INTO CatalogVerbConjugations (Id, VerbId, Tense, Pronoun, Form) "
                f"VALUES ('{gid()}', '{vid}', '{TENSE}', '{pronoun}', '{esc(form)}');"
            )
    write_file("verbs_en.sql", lines)

PREPOSITIONS = [
    ("about", "concerning or approximately"), ("above", "higher than"), ("across", "from one side to another"),
    ("after", "later than or following"), ("against", "in opposition to"), ("along", "following a line"),
    ("among", "surrounded by several"), ("around", "on every side of"), ("at", "specific point or location"),
    ("before", "earlier than"), ("behind", "at the back of"), ("below", "lower than"),
    ("beneath", "under something"), ("beside", "next to"), ("between", "in the space separating two"),
    ("beyond", "farther than"), ("by", "near or through agent"), ("despite", "without being affected by"),
    ("down", "toward a lower place"), ("during", "throughout a period"), ("except", "not including"),
    ("for", "intended to belong to or purpose"), ("from", "point of origin"), ("in", "inside or within"),
    ("inside", "within the interior"), ("into", "movement to the inside"), ("like", "similar to"),
    ("near", "close to"), ("of", "belonging to or about"), ("off", "away from"),
    ("on", "touching surface or day/date"), ("onto", "movement to a surface"), ("opposite", "facing"),
    ("out", "away from inside"), ("outside", "not inside"), ("over", "above or across"),
    ("past", "beyond in place or time"), ("per", "for each"), ("plus", "with the addition of"),
    ("round", "circular movement or around"), ("since", "from a time until now"), ("than", "used in comparisons"),
    ("through", "from one end to the other"), ("throughout", "in every part of"), ("till", "until"),
    ("to", "direction or recipient"), ("toward", "in the direction of"), ("towards", "in the direction of"),
    ("under", "below or less than"), ("underneath", "directly below"), ("until", "up to a time"),
    ("up", "toward a higher place"), ("upon", "on top of formal"), ("with", "accompanied by or using"),
    ("within", "inside limits of"), ("without", "not having"), ("aboard", "on a ship or vehicle"),
    ("amid", "in the middle of"), ("amidst", "surrounded by"), ("anti", "opposed to"),
    ("as", "in the role of"), ("atop", "on top of"), ("bar", "except"),
    ("but", "except"), ("circa", "approximately"), ("concerning", "about"),
    ("considering", "taking into account"), ("despite", "in spite of"), ("downstairs", "on a lower floor"),
    ("due to", "because of"), ("excepting", "excluding"), ("following", "after"),
    ("given", "considering"), ("including", "with as part"), ("minus", "without"),
    ("nearby", "close to"), ("notwithstanding", "in spite of"), ("off of", "from"),
    ("out of", "from inside"), ("owing to", "because of"), ("per", "by means of"),
    ("plus", "in addition to"), ("regarding", "concerning"), ("respecting", "concerning"),
    ("save", "except"), ("than", "compared to"), ("thanks to", "because of"),
    ("unlike", "different from"), ("upstairs", "on an upper floor"), ("versus", "against"),
    ("via", "by way of"), ("with regard to", "concerning"), ("within", "inside"),
]

def gen_prepositions():
    seen = set()
    lines = []
    for word, meaning in PREPOSITIONS:
        k = word.lower()
        if k in seen: continue
        seen.add(k)
        lines.append(
            f"INSERT OR IGNORE INTO CatalogPrepositions (Id, LanguageId, Word, Meaning, Example) "
            f"VALUES ('{gid()}', '{LANG_ID}', '{esc(word)}', '{esc(meaning)}', NULL);"
        )
    write_file("prepositions_en.sql", lines)

PHRASAL = [
    ("ask", "out", "invite on a date"), ("back", "up", "support or move backward"),
    ("break", "down", "stop working or analyze"), ("break", "up", "end a relationship"),
    ("bring", "up", "mention a topic"), ("call", "off", "cancel"), ("carry", "on", "continue"),
    ("catch", "up", "reach the same level"), ("check", "in", "register arrival"),
    ("check", "out", "investigate or leave hotel"), ("come", "across", "find by chance"),
    ("come", "back", "return"), ("come", "up", "arise or approach"), ("cut", "down", "reduce"),
    ("do", "over", "redo completely"), ("drop", "off", "deliver or fall asleep"),
    ("end", "up", "eventually be or do"), ("figure", "out", "understand or solve"),
    ("fill", "in", "complete a form"), ("find", "out", "discover"), ("get", "along", "have a good relationship"),
    ("get", "away", "escape"), ("get", "back", "return"), ("get", "over", "recover from"),
    ("get", "up", "leave bed"), ("give", "up", "stop trying"), ("go", "on", "continue"),
    ("go", "out", "leave or date"), ("grow", "up", "become adult"), ("hand", "in", "submit"),
    ("hang", "out", "spend time casually"), ("hold", "on", "wait"), ("keep", "on", "continue"),
    ("keep", "up", "maintain pace"), ("let", "down", "disappoint"), ("look", "after", "take care of"),
    ("look", "for", "search"), ("look", "forward to", "anticipate eagerly"), ("look", "up", "search for information"),
    ("make", "up", "invent or reconcile"), ("move", "on", "continue forward"), ("pass", "away", "die"),
    ("pay", "back", "return money"), ("pick", "up", "collect or learn"), ("point", "out", "indicate"),
    ("put", "off", "postpone"), ("put", "on", "wear or start"), ("put", "up with", "tolerate"),
    ("run", "into", "meet unexpectedly"), ("run", "out of", "use all of"), ("set", "up", "arrange or establish"),
    ("show", "up", "arrive"), ("shut", "down", "close permanently"), ("sit", "down", "take a seat"),
    ("stand", "up", "rise or fail to meet someone"), ("take", "after", "resemble a relative"),
    ("take", "off", "leave ground or remove"), ("take", "on", "accept responsibility"), ("take", "over", "assume control"),
    ("talk", "over", "discuss"), ("throw", "away", "discard"), ("try", "on", "test clothing"),
    ("turn", "down", "reject or lower volume"), ("turn", "off", "switch off"), ("turn", "on", "switch on"),
    ("turn", "up", "arrive or increase volume"), ("wake", "up", "stop sleeping"), ("warm", "up", "prepare for activity"),
    ("work", "out", "exercise or solve"), ("write", "down", "record in writing"),
    ("add", "up", "total"), ("back", "away", "move backward"), ("blow", "up", "explode or inflate"),
    ("break", "in", "enter forcibly or wear new items"), ("break", "out", "escape or start suddenly"),
    ("bring", "back", "return something"), ("brush", "up on", "review skills"), ("build", "up", "increase gradually"),
    ("call", "back", "return a phone call"), ("calm", "down", "become less agitated"),
    ("carry", "out", "perform a task"), ("catch", "on", "become popular"), ("cheer", "up", "become happier"),
    ("clean", "up", "make tidy"), ("close", "down", "shut permanently"), ("come", "along", "accompany"),
    ("come", "back", "return"), ("count", "on", "rely on"), ("cross", "out", "delete by marking"),
    ("cut", "off", "disconnect or interrupt"), ("deal", "with", "handle a situation"),
    ("die", "down", "become less intense"), ("do", "away with", "abolish"), ("dress", "up", "wear formal clothes"),
    ("drive", "away", "force to leave"), ("drop", "by", "visit briefly"), ("eat", "out", "dine at restaurant"),
    ("fall", "apart", "break into pieces or fail"), ("fall", "behind", "fail to keep pace"),
    ("fight", "back", "resist attack"), ("figure", "out", "solve"), ("fill", "out", "complete a form"),
    ("find", "out", "learn information"), ("get", "ahead", "make progress"), ("get", "by", "manage to survive"),
    ("get", "in", "enter a vehicle"), ("get", "into", "become interested in"), ("get", "off", "leave transport"),
    ("get", "on", "board transport or progress"), ("get", "out", "leave a place"), ("get", "through", "finish or survive"),
    ("give", "away", "donate or reveal"), ("give", "back", "return"), ("give", "in", "surrender"),
    ("go", "ahead", "proceed"), ("go", "away", "leave"), ("go", "back", "return"),
    ("go", "by", "pass or be known as"), ("go", "through", "experience or examine"),
    ("grow", "apart", "become distant"), ("hand", "out", "distribute"), ("hang", "on", "wait briefly"),
    ("hang", "up", "end a phone call"), ("hold", "back", "restrain"), ("hold", "on", "grip or wait"),
    ("join", "in", "participate"), ("keep", "away", "avoid proximity"), ("keep", "from", "prevent"),
    ("kick", "out", "expel"), ("lay", "off", "dismiss from job"), ("leave", "out", "omit"),
    ("let", "in", "allow entry"), ("line", "up", "form a queue"), ("live", "on", "survive with"),
    ("lock", "up", "secure with lock"), ("log", "in", "access an account"), ("log", "out", "exit an account"),
    ("look", "into", "investigate"), ("look", "like", "resemble"), ("look", "out", "be careful"),
    ("make", "out", "discern or succeed"), ("mix", "up", "confuse"), ("move", "in", "start living somewhere"),
    ("move", "out", "stop living somewhere"), ("name", "after", "give the name of"), ("open", "up", "become open"),
    ("own", "up", "admit guilt"), ("pass", "out", "distribute or faint"), ("pay", "off", "finish paying"),
    ("phase", "out", "discontinue gradually"), ("pick", "out", "choose"), ("plug", "in", "connect to power"),
    ("point", "to", "indicate direction"), ("pull", "over", "stop a vehicle at side"),
    ("put", "away", "store in proper place"), ("put", "back", "return to place"), ("put", "down", "place on surface"),
    ("put", "forward", "propose"), ("put", "together", "assemble"), ("ring", "up", "telephone"),
    ("rip", "off", "cheat or steal"), ("rule", "out", "exclude possibility"), ("run", "away", "escape"),
    ("run", "over", "hit with vehicle or review"), ("save", "up", "accumulate money"), ("sell", "out", "sell all stock"),
    ("send", "back", "return by mail"), ("set", "off", "start a journey or trigger"), ("set", "out", "begin a journey"),
    ("settle", "down", "become calm or start family"), ("show", "off", "display proudly"),
    ("shut", "up", "stop talking"), ("sign", "up", "register"), ("slow", "down", "reduce speed"),
    ("sort", "out", "organize or resolve"), ("speak", "up", "talk louder or express opinion"),
    ("speed", "up", "go faster"), ("split", "up", "separate"), ("stand", "by", "wait ready"),
    ("start", "over", "begin again"), ("stay", "up", "not go to bed"), ("step", "down", "resign"),
    ("step", "up", "increase effort"), ("stick", "to", "continue with"), ("stop", "by", "visit briefly"),
    ("switch", "off", "turn off"), ("switch", "on", "turn on"), ("take", "apart", "disassemble"),
    ("take", "back", "return or retract statement"), ("take", "in", "absorb or deceive"),
    ("take", "out", "remove or go on date"), ("take", "up", "start a hobby or fill space"),
    ("tear", "down", "demolish"), ("tear", "up", "rip into pieces"), ("think", "over", "consider carefully"),
    ("throw", "out", "discard"), ("tidy", "up", "make neat"), ("track", "down", "find after searching"),
    ("trip", "over", "fall because of obstacle"), ("try", "out", "test"), ("turn", "around", "reverse direction"),
    ("turn", "in", "submit or go to bed"), ("use", "up", "consume entirely"), ("wait", "on", "serve"),
    ("walk", "out", "leave in protest"), ("ward", "off", "prevent"), ("watch", "out", "be careful"),
    ("wear", "out", "become exhausted or damaged"), ("wind", "up", "end up or tighten"),
    ("wipe", "out", "destroy completely"), ("work", "on", "try to improve"), ("wrap", "up", "finish"),
]

def gen_phrasal():
    seen = set()
    lines = []
    for verb, particle, meaning in PHRASAL:
        k = (verb.lower(), particle.lower())
        if k in seen: continue
        seen.add(k)
        lines.append(
            f"INSERT OR IGNORE INTO CatalogPhrasalVerbs (Id, LanguageId, Verb, Particle, Meaning, Example) "
            f"VALUES ('{gid()}', '{LANG_ID}', '{esc(verb)}', '{esc(particle)}', '{esc(meaning)}', NULL);"
        )
    write_file("phrasal_verbs_en.sql", lines)

ADJECTIVES = [
    "good", "new", "first", "last", "long", "great", "little", "own", "other", "old",
    "right", "big", "high", "different", "small", "large", "next", "early", "young", "important",
    "few", "public", "bad", "same", "able", "happy", "sure", "clear", "recent", "strong",
    "possible", "whole", "free", "true", "full", "special", "easy", "ready", "simple", "nice",
    "cold", "hot", "warm", "cool", "dark", "light", "bright", "deep", "wide", "narrow",
    "thick", "thin", "heavy", "soft", "hard", "smooth", "rough", "clean", "dirty", "wet",
    "dry", "empty", "busy", "quiet", "loud", "fast", "slow", "quick", "late", "tired",
    "hungry", "rich", "poor", "expensive", "cheap", "beautiful", "ugly", "pretty", "handsome", "friendly",
    "kind", "mean", "polite", "rude", "honest", "brave", "afraid", "angry", "calm", "nervous",
    "excited", "bored", "interested", "surprised", "worried", "confident", "shy", "proud", "jealous", "lonely",
    "married", "single", "pregnant", "sick", "healthy", "alive", "dead", "safe", "dangerous", "careful",
    "careless", "clever", "stupid", "smart", "wise", "silly", "funny", "serious", "strict", "gentle",
    "patient", "impatient", "generous", "selfish", "lazy", "active", "popular", "famous", "unknown", "common",
    "rare", "strange", "normal", "usual", "unusual", "perfect", "excellent", "wonderful", "terrible", "awful",
    "amazing", "boring", "interesting", "difficult", "impossible", "necessary", "useful", "useless", "helpful", "harmful",
    "comfortable", "uncomfortable", "convenient", "modern", "ancient", "traditional", "foreign", "local", "national", "international",
    "political", "economic", "social", "cultural", "environmental", "medical", "legal", "official", "personal", "professional",
    "academic", "scientific", "technical", "practical", "theoretical", "physical", "mental", "emotional", "spiritual", "financial",
    "commercial", "industrial", "agricultural", "urban", "rural", "northern", "southern", "eastern", "western", "central",
    "upper", "lower", "inner", "outer", "main", "extra", "basic", "advanced", "primary", "secondary",
    "final", "initial", "original", "similar", "equal", "opposite", "positive", "negative", "neutral", "direct",
    "indirect", "open", "closed", "public", "private", "secret", "visible", "invisible", "obvious", "hidden",
    "automatic", "manual", "digital", "electric", "electronic", "mechanical", "organic", "natural", "artificial", "synthetic",
    "fresh", "stale", "raw", "cooked", "sweet", "sour", "bitter", "salty", "spicy", "mild",
    "sharp", "blunt", "flat", "round", "square", "straight", "curved", "solid", "liquid", "frozen",
    "wooden", "metal", "plastic", "glass", "golden", "silver", "colorful", "pale", "vivid", "dull",
]

ADVERBS = [
    "always", "usually", "often", "sometimes", "rarely", "never", "already", "still", "yet", "just",
    "soon", "now", "then", "today", "tomorrow", "yesterday", "here", "there", "everywhere", "anywhere",
    "nowhere", "somewhere", "inside", "outside", "upstairs", "downstairs", "abroad", "away", "back", "forward",
    "quickly", "slowly", "carefully", "easily", "hard", "well", "badly", "loudly", "quietly", "softly",
    "clearly", "simply", "really", "very", "quite", "rather", "too", "enough", "almost", "nearly",
    "probably", "possibly", "certainly", "definitely", "maybe", "perhaps", "surely", "obviously", "apparently", "actually",
    "especially", "particularly", "generally", "normally", "typically", "usually", "frequently", "constantly", "continuously", "immediately",
    "suddenly", "gradually", "eventually", "finally", "recently", "lately", "currently", "previously", "formerly", "initially",
    "originally", "ultimately", "entirely", "completely", "totally", "fully", "partly", "mostly", "mainly", "largely",
    "slightly", "barely", "hardly", "scarcely", "extremely", "incredibly", "absolutely", "totally", "highly", "deeply",
    "strongly", "firmly", "gently", "politely", "rudely", "honestly", "truly", "exactly", "approximately", "roughly",
    "directly", "indirectly", "automatically", "manually", "digitally", "physically", "mentally", "emotionally", "seriously", "literally",
    "together", "apart", "alone", "separately", "jointly", "equally", "similarly", "differently", "otherwise", "instead",
    "also", "too", "either", "neither", "both", "only", "even", "still", "yet", "again",
    "once", "twice", "thrice", "first", "second", "last", "next", "before", "after", "during",
    "while", "when", "whenever", "where", "wherever", "why", "how", "however", "therefore", "thus",
    "hence", "moreover", "furthermore", "besides", "meanwhile", "otherwise", "nevertheless", "nonetheless", "although", "though",
]

COLLOCATIONS = [
    ("make a decision", "decide something"), ("take a break", "rest briefly"), ("do homework", "complete school assignments"),
    ("have breakfast", "eat morning meal"), ("catch a cold", "become ill"), ("pay attention", "focus"),
    ("keep a promise", "fulfill commitment"), ("break the law", "do something illegal"), ("lose weight", "become thinner"),
    ("gain experience", "acquire knowledge through practice"), ("run a business", "manage a company"),
    ("meet a deadline", "finish on time"), ("reach an agreement", "come to mutual understanding"),
    ("solve a problem", "find a solution"), ("raise awareness", "increase knowledge about issue"),
    ("take responsibility", "accept duty"), ("make progress", "advance forward"), ("do research", "investigate systematically"),
    ("have fun", "enjoy oneself"), ("spend time", "use time doing something"), ("waste time", "use time unproductively"),
    ("save money", "keep money for future"), ("earn a living", "make money to survive"), ("find a job", "get employment"),
    ("apply for a job", "request employment"), ("get married", "enter marriage"), ("have children", "become a parent"),
    ("tell the truth", "speak honestly"), ("keep a secret", "not reveal information"), ("break a record", "exceed previous best"),
    ("set a goal", "establish an objective"), ("achieve success", "accomplish desired outcome"), ("face a challenge", "confront difficulty"),
    ("overcome obstacles", "surmount difficulties"), ("build confidence", "develop self-assurance"), ("gain knowledge", "acquire information"),
    ("broaden horizons", "expand experience"), ("deepen understanding", "increase comprehension"), ("strengthen relationships", "improve connections"),
    ("maintain balance", "keep equilibrium"), ("restore order", "return to organized state"), ("establish rules", "create regulations"),
    ("enforce laws", "ensure compliance"), ("violate rights", "infringe freedoms"), ("protect citizens", "safeguard people"),
    ("ensure safety", "guarantee security"), ("prevent accidents", "avoid mishaps"), ("cause damage", "create harm"),
    ("repair damage", "fix harm done"), ("reduce costs", "lower expenses"), ("increase profits", "raise earnings"),
    ("boost sales", "improve revenue"), ("launch a product", "introduce new item"), ("expand market", "grow customer base"),
    ("conduct a survey", "carry out questionnaire"), ("analyze data", "examine information"), ("draw conclusions", "reach judgments"),
    ("present findings", "show results"), ("publish results", "make results public"), ("conduct experiments", "perform tests"),
    ("test a hypothesis", "check proposed explanation"), ("gather evidence", "collect proof"), ("support a claim", "back up assertion"),
    ("refute an argument", "disprove reasoning"), ("express an opinion", "state a view"), ("share ideas", "communicate thoughts"),
    ("exchange views", "discuss perspectives"), ("reach consensus", "agree collectively"), ("resolve conflicts", "settle disputes"),
    ("negotiate terms", "discuss conditions"), ("sign a contract", "formalize agreement"), ("terminate employment", "end a job"),
    ("submit a report", "hand in document"), ("attend a meeting", "be present at gathering"), ("schedule an appointment", "arrange a meeting"),
    ("cancel a reservation", "void a booking"), ("confirm attendance", "verify presence"), ("extend an invitation", "invite someone"),
    ("accept an offer", "agree to proposal"), ("reject a proposal", "decline suggestion"), ("consider options", "think about choices"),
    ("weigh alternatives", "compare options"), ("make a choice", "select one option"), ("change one's mind", "alter decision"),
    ("take notes", "write down information"), ("review material", "go over content"), ("pass an exam", "succeed in test"),
    ("fail a test", "not pass examination"), ("improve skills", "enhance abilities"), ("develop talent", "cultivate ability"),
    ("master a subject", "become expert"), ("pursue education", "seek learning"), ("graduate from university", "complete degree"),
    ("enroll in a course", "register for class"), ("drop a class", "leave a course"), ("complete assignments", "finish tasks"),
    ("meet requirements", "satisfy conditions"), ("exceed expectations", "surpass anticipated results"), ("fall short", "not reach goal"),
    ("set standards", "establish criteria"), ("maintain quality", "keep high standard"), ("ensure accuracy", "guarantee correctness"),
    ("avoid mistakes", "prevent errors"), ("correct errors", "fix mistakes"), ("learn from failure", "gain insight from loss"),
    ("embrace change", "accept transformation"), ("adapt to circumstances", "adjust to conditions"), ("cope with stress", "manage pressure"),
    ("handle pressure", "deal with stress"), ("manage time", "organize schedule"), ("prioritize tasks", "rank by importance"),
    ("delegate responsibilities", "assign duties to others"), ("coordinate efforts", "organize teamwork"), ("collaborate effectively", "work well together"),
    ("communicate clearly", "express understandably"), ("listen carefully", "pay close attention"), ("ask questions", "seek information"),
    ("provide feedback", "give response"), ("offer support", "give help"), ("show appreciation", "express gratitude"),
    ("express concern", "show worry"), ("voice complaints", "state dissatisfaction"), ("file a complaint", "submit grievance"),
    ("seek advice", "ask for guidance"), ("follow instructions", "obey directions"), ("ignore warnings", "disregard cautions"),
    ("take precautions", "act preventively"), ("minimize risks", "reduce dangers"), ("maximize benefits", "increase advantages"),
    ("optimize performance", "improve results"), ("enhance productivity", "boost output"), ("streamline processes", "make more efficient"),
    ("implement changes", "put modifications into effect"), ("monitor progress", "track advancement"), ("evaluate results", "assess outcomes"),
    ("measure success", "quantify achievement"), ("celebrate victories", "honor wins"), ("mourn losses", "grieve defeats"),
    ("recover quickly", "bounce back fast"), ("persevere through difficulties", "continue despite hardship"),
    ("remain optimistic", "stay positive"), ("stay motivated", "keep driven"), ("work hard", "put in effort"),
    ("play fair", "act honestly in competition"), ("fight injustice", "oppose unfairness"), ("promote equality", "advocate fairness"),
    ("defend rights", "protect entitlements"), ("respect differences", "honor diversity"), ("value honesty", "appreciate truthfulness"),
    ("practice patience", "exercise forbearance"), ("demonstrate courage", "show bravery"), ("exhibit leadership", "display guidance ability"),
]

IDIOMS = [
    ("break the ice", "start a conversation in a social setting"),
    ("hit the nail on the head", "be exactly right about something"),
    ("once in a blue moon", "very rarely"),
    ("piece of cake", "something very easy"),
    ("under the weather", "feeling slightly ill"),
    ("spill the beans", "reveal a secret"),
    ("cost an arm and a leg", "be very expensive"),
    ("let the cat out of the bag", "accidentally reveal a secret"),
    ("kill two birds with one stone", "achieve two things at once"),
    ("the ball is in your court", "it is your turn to act"),
    ("bite the bullet", "face a difficult situation bravely"),
    ("break a leg", "good luck"),
    ("call it a day", "stop working for the day"),
    ("cut corners", "do something poorly to save time or money"),
    ("get out of hand", "become impossible to control"),
    ("hang in there", "persist through difficulty"),
    ("hit the sack", "go to bed"),
    ("it's not rocket science", "it is not complicated"),
    ("keep an eye on", "watch carefully"),
    ("miss the boat", "miss an opportunity"),
    ("no pain no gain", "effort is required for reward"),
    ("on the ball", "alert and competent"),
    ("pull someone's leg", "joke or tease someone"),
    ("speak of the devil", "the person just mentioned has appeared"),
    ("the best of both worlds", "advantages of two different things"),
    ("time flies", "time passes quickly"),
    ("to get bent out of shape", "become upset or angry"),
    ("wrap your head around", "understand something complex"),
    ("your guess is as good as mine", "I do not know either"),
    ("a blessing in disguise", "something good that seemed bad at first"),
    ("a dime a dozen", "very common and of little value"),
    ("add insult to injury", "make a bad situation worse"),
    ("at the drop of a hat", "immediately without hesitation"),
    ("back to the drawing board", "start over after failure"),
    ("ball is in your court", "your responsibility to act"),
    ("barking up the wrong tree", "pursuing a mistaken course"),
    ("beating around the bush", "avoiding the main topic"),
    ("best thing since sliced bread", "an excellent invention or idea"),
    ("better late than never", "doing something late is better than not at all"),
    ("burn the midnight oil", "work late into the night"),
    ("by the skin of your teeth", "narrowly escape or succeed"),
    ("caught between a rock and a hard place", "faced with two difficult choices"),
    ("chew the fat", "chat casually"),
    ("cold feet", "nervousness before an event"),
    ("cry over spilled milk", "complain about something that cannot be changed"),
    ("curiosity killed the cat", "being too curious can cause trouble"),
    ("cut to the chase", "get to the point"),
    ("devil's advocate", "argue an opposing view for discussion"),
    ("don't count your chickens", "do not assume success before it happens"),
    ("down to earth", "practical and realistic"),
    ("draw the line", "set a limit"),
    ("drive someone up the wall", "greatly annoy someone"),
    ("drop in the bucket", "a very small amount compared to the whole"),
    ("elephant in the room", "an obvious problem no one discusses"),
    ("every cloud has a silver lining", "good can be found in bad situations"),
    ("feel under the weather", "feel slightly sick"),
    ("give the benefit of the doubt", "believe someone without proof"),
    ("go the extra mile", "make more effort than expected"),
    ("good things come to those who wait", "patience is rewarded"),
    ("grass is always greener", "others' situations seem better"),
    ("head in the clouds", "be unrealistic or daydreaming"),
    ("hear it through the grapevine", "learn through rumor"),
    ("hit the books", "study hard"),
    ("in hot water", "in trouble"),
    ("in the same boat", "in the same difficult situation"),
    ("it takes two to tango", "both parties share responsibility"),
    ("jump on the bandwagon", "join a popular trend"),
    ("keep your chin up", "stay cheerful in difficulty"),
    ("last straw", "final problem that causes failure"),
    ("leave no stone unturned", "try every possible way"),
    ("let sleeping dogs lie", "avoid restarting an old conflict"),
    ("make a long story short", "summarize briefly"),
    ("method to my madness", "there is reason behind strange behavior"),
    ("not my cup of tea", "not to my taste"),
    ("off the hook", "no longer in trouble or obligated"),
    ("on thin ice", "in a risky situation"),
    ("out of the blue", "unexpectedly"),
    ("play it by ear", "improvise rather than plan"),
    ("pull yourself together", "calm down and regain composure"),
    ("put all eggs in one basket", "risk everything on one venture"),
    ("rain cats and dogs", "rain very heavily"),
    ("read between the lines", "understand the hidden meaning"),
    ("ring a bell", "sound familiar"),
    ("rise and shine", "wake up and be active"),
    ("rule of thumb", "general practical principle"),
    ("see eye to eye", "agree completely"),
    ("sit on the fence", "remain undecided"),
    ("steal someone's thunder", "take attention from someone"),
    ("take it with a grain of salt", "not take something too seriously"),
    ("the whole nine yards", "everything possible"),
    ("through thick and thin", "in good times and bad"),
    ("throw in the towel", "give up"),
    ("twist someone's arm", "persuade someone forcefully"),
    ("up in the air", "undecided or uncertain"),
    ("when pigs fly", "something that will never happen"),
    ("wild goose chase", "a pointless search"),
    ("you can say that again", "I strongly agree"),
    ("actions speak louder than words", "what you do matters more than what you say"),
    ("all ears", "listening attentively"),
    ("apple of my eye", "someone dearly loved"),
    ("as right as rain", "in perfect health or condition"),
    ("at the end of the day", "ultimately"),
    ("beat a dead horse", "waste effort on a settled matter"),
    ("bend over backwards", "try very hard to help"),
    ("big picture", "the overall perspective"),
    ("bird's eye view", "a general overview from above"),
    ("blessing in disguise", "hidden benefit in misfortune"),
    ("break the bank", "cost too much money"),
    ("bring home the bacon", "earn money for the family"),
    ("burn bridges", "destroy relationships permanently"),
    ("bury the hatchet", "make peace"),
    ("by hook or by crook", "by any means necessary"),
    ("call the shots", "be in charge of decisions"),
    ("caught red-handed", "caught in the act of wrongdoing"),
    ("chicken out", "lose courage and not do something"),
    ("close but no cigar", "almost but not quite successful"),
    ("come hell or high water", "no matter what difficulties arise"),
    ("cross that bridge when you come to it", "deal with problems when they arise"),
    ("cut someone some slack", "be less critical or demanding"),
    ("easy as pie", "very easy"),
    ("face the music", "accept consequences of actions"),
    ("fair and square", "honestly and justly"),
    ("few and far between", "rare"),
    ("fit as a fiddle", "in excellent health"),
    ("fly off the handle", "become suddenly angry"),
    ("fortune favors the bold", "bold people have more success"),
    ("get a taste of your own medicine", "experience what you did to others"),
    ("get cold feet", "become too nervous to proceed"),
    ("get your act together", "organize yourself effectively"),
    ("give someone the cold shoulder", "ignore someone deliberately"),
    ("go back to the drawing board", "start planning again from scratch"),
    ("go down in flames", "fail spectacularly"),
    ("go out on a limb", "take a risk"),
    ("go the whole hog", "do something completely or thoroughly"),
    ("golden opportunity", "an excellent chance"),
    ("green thumb", "talent for gardening"),
    ("hard nut to crack", "a difficult problem or person"),
    ("have a chip on your shoulder", "be angry about a past grievance"),
    ("have bigger fish to fry", "have more important things to do"),
    ("have your head in the clouds", "be unrealistic"),
    ("hit the road", "begin a journey"),
    ("hold your horses", "wait and be patient"),
    ("in a nutshell", "in summary"),
    ("in the nick of time", "just in time"),
    ("itching to", "very eager to do something"),
    ("jump the gun", "start too early"),
    ("keep a straight face", "not laugh or show emotion"),
    ("know the ropes", "know how things work"),
    ("lend an ear", "listen sympathetically"),
    ("let off steam", "release pent-up energy or anger"),
    ("like a fish out of water", "uncomfortable in unfamiliar situation"),
    ("live and learn", "gain wisdom from experience"),
    ("long story short", "to summarize"),
    ("make ends meet", "have enough money to live"),
    ("nip it in the bud", "stop something early"),
    ("on cloud nine", "extremely happy"),
    ("on the same page", "in agreement"),
    ("open a can of worms", "create a complicated problem"),
    ("out of the frying pan into the fire", "go from bad to worse"),
    ("over the moon", "extremely delighted"),
    ("pass with flying colors", "succeed brilliantly"),
    ("penny for your thoughts", "asking what someone is thinking"),
    ("play devil's advocate", "argue opposite side for debate"),
    ("pull strings", "use influence to get something"),
    ("put your foot in your mouth", "say something embarrassing"),
    ("quick and dirty", "fast but not thorough"),
    ("raining buckets", "raining very hard"),
    ("rock the boat", "cause trouble in a stable situation"),
    ("roll with the punches", "adapt to difficulties"),
    ("run out of steam", "lose energy or enthusiasm"),
    ("saved by the bell", "rescued from difficulty at last moment"),
    ("second nature", "something done instinctively"),
    ("sell like hotcakes", "sell quickly and in large numbers"),
    ("set the record straight", "correct a misunderstanding"),
    ("sick and tired", "very annoyed or exhausted"),
    ("skating on thin ice", "in a risky situation"),
    ("sleep on it", "delay decision until next day"),
    ("smell a rat", "suspect deception"),
    ("so far so good", "progress is satisfactory so far"),
    ("spick and span", "very clean and tidy"),
    ("stand one's ground", "maintain one's position"),
    ("start from scratch", "begin from the beginning"),
    ("stick to your guns", "maintain your position firmly"),
    ("straight from the horse's mouth", "from the original source"),
    ("take a rain check", "postpone to a later time"),
    ("take the bull by the horns", "face a problem directly"),
    ("the icing on the cake", "an extra benefit"),
    ("the last straw", "final tolerable incident"),
    ("think outside the box", "think creatively"),
    ("throw caution to the wind", "act recklessly"),
    ("tickled pink", "very pleased"),
    ("tie the knot", "get married"),
    ("time is money", "time is valuable"),
    ("tip of the iceberg", "small visible part of larger problem"),
    ("to make matters worse", "additionally worsen a situation"),
    ("tongue in cheek", "said ironically not seriously"),
    ("turn a blind eye", "deliberately ignore wrongdoing"),
    ("under your nose", "right in front of you unnoticed"),
    ("up to speed", "fully informed or at required level"),
    ("vanish into thin air", "disappear completely"),
    ("walk on eggshells", "be very careful not to offend"),
    ("water under the bridge", "past events no longer important"),
    ("wear many hats", "have multiple roles"),
    ("weather the storm", "survive a difficult period"),
    ("wet behind the ears", "inexperienced and naive"),
    ("win-win situation", "outcome good for all parties"),
    ("word of mouth", "spoken communication between people"),
    ("work like a charm", "work perfectly"),
    ("worth its weight in gold", "extremely valuable"),
    ("you can't judge a book by its cover", "appearance is not everything"),
    ("your name is mud", "you are in disgrace"),
    ("zero in on", "focus precisely on something"),
]

SAYINGS = [
    ("Actions speak louder than words.", "What you do is more important than what you say."),
    ("Better late than never.", "It is better to do something late than not at all."),
    ("Don't count your chickens before they hatch.", "Do not assume success before it happens."),
    ("Every cloud has a silver lining.", "There is something good in every bad situation."),
    ("Honesty is the best policy.", "Being truthful is always the right choice."),
    ("If it ain't broke, don't fix it.", "Do not change something that works well."),
    ("It takes two to tango.", "Both people share responsibility in a conflict."),
    ("Knowledge is power.", "Being informed gives you strength."),
    ("Laughter is the best medicine.", "Humor helps healing and well-being."),
    ("No pain, no gain.", "Effort and hardship lead to reward."),
    ("Practice makes perfect.", "Repeated effort improves skill."),
    ("The early bird catches the worm.", "Those who act early have an advantage."),
    ("Time heals all wounds.", "Emotional pain lessens over time."),
    ("When in Rome, do as the Romans do.", "Adapt to local customs when visiting."),
    ("Where there is a will, there is a way.", "Determination finds a solution."),
    ("You reap what you sow.", "Your actions determine your outcomes."),
    ("A penny saved is a penny earned.", "Saving money is as valuable as earning it."),
    ("Absence makes the heart grow fonder.", "Being apart increases affection."),
    ("All good things must come to an end.", "Nothing lasts forever."),
    ("All that glitters is not gold.", "Appearances can be deceiving."),
    ("An apple a day keeps the doctor away.", "Healthy habits prevent illness."),
    ("Beggars can't be choosers.", "People with few options must accept what they get."),
    ("Birds of a feather flock together.", "Similar people associate with each other."),
    ("Blood is thicker than water.", "Family bonds are stronger than others."),
    ("Charity begins at home.", "Help your family before helping strangers."),
    ("Cleanliness is next to godliness.", "Being clean is morally good."),
    ("Curiosity killed the cat.", "Being too inquisitive can be dangerous."),
    ("Discretion is the better part of valor.", "It is wise to avoid unnecessary risks."),
    ("Do unto others as you would have them do unto you.", "Treat others as you wish to be treated."),
    ("Don't bite the hand that feeds you.", "Do not harm those who help you."),
    ("Don't cry over spilled milk.", "Do not dwell on past mistakes."),
    ("Don't put all your eggs in one basket.", "Do not risk everything on one plan."),
    ("Early to bed and early to rise makes a man healthy, wealthy, and wise.", "Good sleep habits lead to success."),
    ("Easy come, easy go.", "Things gained quickly are lost quickly."),
    ("Fortune favors the bold.", "Brave people are more likely to succeed."),
    ("Good things come to those who wait.", "Patience is rewarded."),
    ("Great minds think alike.", "Intelligent people often agree."),
    ("Haste makes waste.", "Rushing leads to mistakes."),
    ("Hope for the best, prepare for the worst.", "Be optimistic but ready for problems."),
    ("If you can't beat them, join them.", "Adapt when you cannot win."),
    ("If you want something done right, do it yourself.", "Trust yourself for quality work."),
    ("Ignorance is bliss.", "Not knowing can be happier than knowing."),
    ("Imitation is the sincerest form of flattery.", "Copying shows admiration."),
    ("It is better to give than to receive.", "Generosity is more valuable than getting."),
    ("It is never too late to learn.", "Education has no age limit."),
    ("Keep your friends close and your enemies closer.", "Monitor those who might harm you."),
    ("Let sleeping dogs lie.", "Avoid restarting old conflicts."),
    ("Life is what you make it.", "Your attitude shapes your experience."),
    ("Look before you leap.", "Consider consequences before acting."),
    ("Many hands make light work.", "Teamwork makes tasks easier."),
    ("Money doesn't grow on trees.", "Money must be earned and is limited."),
    ("Necessity is the mother of invention.", "Need drives creative solutions."),
    ("No man is an island.", "People need social connection."),
    ("Nothing ventured, nothing gained.", "You must take risks to achieve."),
    ("Old habits die hard.", "Long-established behaviors are hard to change."),
    ("One man's trash is another man's treasure.", "Value is subjective."),
    ("Out of sight, out of mind.", "We forget what we do not see."),
    ("Patience is a virtue.", "Waiting calmly is morally good."),
    ("People who live in glass houses shouldn't throw stones.", "Do not criticize others for faults you share."),
    ("Practice what you preach.", "Act according to your stated beliefs."),
    ("Rome wasn't built in a day.", "Important work takes time."),
    ("Seeing is believing.", "Direct experience convinces best."),
    ("Silence is golden.", "Sometimes saying nothing is best."),
    ("Still waters run deep.", "Quiet people may be profound."),
    ("The grass is always greener on the other side.", "Others' situations always seem better."),
    ("The pen is mightier than the sword.", "Writing and ideas are more powerful than force."),
    ("The proof of the pudding is in the eating.", "Results matter more than promises."),
    ("The squeaky wheel gets the grease.", "Those who complain get attention."),
    ("There is no place like home.", "Home is uniquely comfortable."),
    ("There is no such thing as a free lunch.", "Everything has a hidden cost."),
    ("Time is money.", "Time has economic value."),
    ("To err is human; to forgive, divine.", "Mistakes are natural; forgiveness is noble."),
    ("Too many cooks spoil the broth.", "Too many people ruin a project."),
    ("Two heads are better than one.", "Collaboration improves results."),
    ("Two wrongs don't make a right.", "Revenge does not justify wrongdoing."),
    ("Variety is the spice of life.", "Diversity makes life interesting."),
    ("Walk a mile in someone's shoes.", "Understand others by experiencing their life."),
    ("Waste not, want not.", "Using resources wisely prevents need."),
    ("What goes around comes around.", "Actions eventually return to you."),
    ("When the cat's away, the mice will play.", "People misbehave without supervision."),
    ("You can lead a horse to water, but you can't make it drink.", "You cannot force someone to act."),
    ("You can't have your cake and eat it too.", "You cannot have two incompatible things."),
    ("You can't judge a book by its cover.", "Do not judge by appearance alone."),
    ("You can't make an omelet without breaking eggs.", "Achievement requires some sacrifice."),
    ("You catch more flies with honey than with vinegar.", "Kindness is more effective than harshness."),
    ("A chain is only as strong as its weakest link.", "The weakest part limits the whole."),
    ("A friend in need is a friend indeed.", "True friends help in difficult times."),
    ("A journey of a thousand miles begins with a single step.", "Great achievements start small."),
    ("A stitch in time saves nine.", "Fixing problems early prevents bigger ones."),
    ("A watched pot never boils.", "Waiting impatiently makes time feel slower."),
    ("As you sow, so shall you reap.", "Your actions determine your results."),
    ("Beauty is in the eye of the beholder.", "Beauty is subjective."),
    ("Better safe than sorry.", "Caution prevents regret."),
    ("Clothes don't make the man.", "Appearance does not define character."),
    ("Don't judge a book by its cover.", "Outward appearance is misleading."),
    ("Every dog has its day.", "Everyone has a moment of success."),
    ("Familiarity breeds contempt.", "Knowing someone well can reduce respect."),
    ("Give credit where credit is due.", "Acknowledge others' contributions."),
    ("Good fences make good neighbors.", "Clear boundaries improve relationships."),
    ("He who laughs last laughs best.", "Final success matters most."),
    ("History repeats itself.", "Past patterns recur."),
    ("Home is where the heart is.", "Emotional attachment defines home."),
    ("If the shoe fits, wear it.", "Accept criticism that applies to you."),
    ("In unity there is strength.", "Together people are stronger."),
    ("It is a small world.", "Unexpected connections exist everywhere."),
    ("Jack of all trades, master of none.", "Knowing many things means mastering none."),
    ("Laugh and the world laughs with you.", "Positivity attracts others."),
    ("Let bygones be bygones.", "Forgive and forget the past."),
    ("Life is short.", "Make the most of limited time."),
    ("Live and let live.", "Allow others their own way of life."),
    ("Make hay while the sun shines.", "Take advantage of good conditions."),
    ("Mighty oaks from little acorns grow.", "Great things start small."),
    ("Never say never.", "Do not rule out possibilities."),
    ("No news is good news.", "Absence of bad reports is reassuring."),
    ("One good turn deserves another.", "Kindness should be reciprocated."),
    ("Opportunity knocks but once.", "Seize chances when they appear."),
    ("Penny wise, pound foolish.", "Saving small amounts while wasting large ones."),
    ("Prevention is better than cure.", "Avoiding problems beats fixing them."),
    ("Pride comes before a fall.", "Overconfidence leads to failure."),
    ("Put your money where your mouth is.", "Back words with action or money."),
    ("Quality over quantity.", "Better to have less of high quality."),
    ("Respect is earned, not given.", "Respect must be deserved."),
    ("Rome was not built in a day.", "Great achievements require time."),
    ("Slow and steady wins the race.", "Consistent effort succeeds."),
    ("Speak softly and carry a big stick.", "Be diplomatic but prepared."),
    ("Strike while the iron is hot.", "Act when conditions are favorable."),
    ("The best things in life are free.", "Love and nature cost nothing."),
    ("The customer is always right.", "Satisfy customers in business."),
    ("The devil is in the details.", "Small things cause big problems."),
    ("The more the merrier.", "More people make events better."),
    ("The only constant is change.", "Change is inevitable."),
    ("The show must go on.", "Continue despite difficulties."),
    ("There are two sides to every story.", "Consider multiple perspectives."),
    ("Think before you speak.", "Consider words carefully."),
    ("United we stand, divided we fall.", "Unity brings strength."),
    ("Well begun is half done.", "A good start makes success easier."),
    ("What doesn't kill you makes you stronger.", "Hardship builds resilience."),
    ("When life gives you lemons, make lemonade.", "Make the best of bad situations."),
    ("Where there's smoke, there's fire.", "Rumors often have some truth."),
    ("You are what you eat.", "Diet affects health and character."),
    ("You only live once.", "Take chances in life."),
]

CONTRACTIONS = [
    ("I'm", "I am"), ("you're", "you are"), ("he's", "he is"), ("she's", "she is"), ("it's", "it is"),
    ("we're", "we are"), ("they're", "they are"), ("I've", "I have"), ("you've", "you have"),
    ("we've", "we have"), ("they've", "they have"), ("I'd", "I would"), ("you'd", "you would"),
    ("he'd", "he would"), ("she'd", "she would"), ("we'd", "we would"), ("they'd", "they would"),
    ("I'll", "I will"), ("you'll", "you will"), ("he'll", "he will"), ("she'll", "she will"),
    ("it'll", "it will"), ("we'll", "we will"), ("they'll", "they will"), ("isn't", "is not"),
    ("aren't", "are not"), ("wasn't", "was not"), ("weren't", "were not"), ("haven't", "have not"),
    ("hasn't", "has not"), ("hadn't", "had not"), ("won't", "will not"), ("wouldn't", "would not"),
    ("don't", "do not"), ("doesn't", "does not"), ("didn't", "did not"), ("can't", "cannot"),
    ("couldn't", "could not"), ("shouldn't", "should not"), ("mustn't", "must not"),
    ("mightn't", "might not"), ("needn't", "need not"), ("shan't", "shall not"), ("let's", "let us"),
    ("that's", "that is"), ("there's", "there is"), ("here's", "here is"), ("what's", "what is"),
    ("who's", "who is"), ("where's", "where is"), ("when's", "when is"), ("how's", "how is"),
    ("why's", "why is"), ("ain't", "am not / is not / are not"), ("y'all", "you all"),
    ("ma'am", "madam"), ("o'clock", "of the clock"), ("'cause", "because"), ("'til", "until"),
    ("'round", "around"), ("'em", "them"), ("'n", "and"), ("c'mon", "come on"),
    ("gimme", "give me"), ("gonna", "going to"), ("gotta", "got to"), ("kinda", "kind of"),
    ("lemme", "let me"), ("lotta", "lot of"), ("outta", "out of"), ("sorta", "sort of"),
    ("wanna", "want to"), ("dunno", "do not know"), ("could've", "could have"),
    ("should've", "should have"), ("would've", "would have"), ("might've", "might have"),
    ("must've", "must have"), ("who've", "who have"), ("that'll", "that will"),
    ("this'll", "this will"), ("there'll", "there will"), ("there've", "there have"),
    ("where've", "where have"), ("what've", "what have"), ("how'd", "how did"),
    ("what'd", "what did"), ("that'd", "that would"), ("who'd", "who would"),
    ("it'd", "it would"), ("y'all're", "you all are"), ("y'all've", "you all have"),
    ("y'all'd", "you all would"), ("o'er", "over"), ("ne'er", "never"), ("e'er", "ever"),
    ("'twas", "it was"), ("'tis", "it is"), ("'twere", "it were"),
]

def gen_adjectives():
    seen = set()
    lines = []
    for w in ADJECTIVES:
        k = w.lower()
        if k in seen: continue
        seen.add(k)
        lines.append(
            f"INSERT OR IGNORE INTO CatalogAdjectives (Id, LanguageId, Word, ComparativeForm, SuperlativeForm, Translation) "
            f"VALUES ('{gid()}', '{LANG_ID}', '{esc(w)}', NULL, NULL, NULL);"
        )
    write_file("adjectives_en.sql", lines)

def gen_adverbs():
    seen = set()
    lines = []
    for w in ADVERBS:
        k = w.lower()
        if k in seen: continue
        seen.add(k)
        lines.append(
            f"INSERT OR IGNORE INTO CatalogAdverbs (Id, LanguageId, Word, Translation, Category) "
            f"VALUES ('{gid()}', '{LANG_ID}', '{esc(w)}', NULL, NULL);"
        )
    write_file("adverbs_en.sql", lines)

def gen_collocations():
    seen = set()
    lines = []
    for phrase, meaning in COLLOCATIONS:
        k = phrase.lower()
        if k in seen: continue
        seen.add(k)
        lines.append(
            f"INSERT OR IGNORE INTO CatalogCollocations (Id, LanguageId, Phrase, Meaning, Example) "
            f"VALUES ('{gid()}', '{LANG_ID}', '{esc(phrase)}', '{esc(meaning)}', NULL);"
        )
    write_file("collocations_en.sql", lines)

def gen_idioms():
    seen = set()
    lines = []
    for text, meaning in IDIOMS:
        k = text.lower()
        if k in seen: continue
        seen.add(k)
        lines.append(
            f"INSERT OR IGNORE INTO CatalogIdioms (Id, LanguageId, Text, Meaning, Example) "
            f"VALUES ('{gid()}', '{LANG_ID}', '{esc(text)}', '{esc(meaning)}', NULL);"
        )
    write_file("idioms_en.sql", lines)

def gen_sayings():
    seen = set()
    lines = []
    for text, meaning in SAYINGS:
        k = text.lower()
        if k in seen: continue
        seen.add(k)
        lines.append(
            f"INSERT OR IGNORE INTO CatalogSayings (Id, LanguageId, Text, Meaning) "
            f"VALUES ('{gid()}', '{LANG_ID}', '{esc(text)}', '{esc(meaning)}');"
        )
    write_file("sayings_en.sql", lines)

def gen_contractions():
    seen = set()
    lines = []
    for c, full in CONTRACTIONS:
        k = c.lower()
        if k in seen: continue
        seen.add(k)
        lines.append(
            f"INSERT OR IGNORE INTO CatalogContractions (Id, LanguageId, Contraction, FullForm, Example) "
            f"VALUES ('{gid()}', '{LANG_ID}', '{esc(c)}', '{esc(full)}', NULL);"
        )
    write_file("contractions_en.sql", lines)

if __name__ == "__main__":
    gen_verbs()
    gen_prepositions()
    gen_phrasal()
    gen_adjectives()
    gen_adverbs()
    gen_collocations()
    gen_idioms()
    gen_sayings()
    gen_contractions()
