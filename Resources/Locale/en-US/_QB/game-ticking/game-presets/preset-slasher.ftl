roles-antag-slasher-name = Slasher
roles-antag-slasher-objective = Survive and terrorize the station.
objective-issuer-slasher = The Shadows
slasher-role-greeting = You are the Slasher.
guide-entry-slasher = Slasher
ghost-role-information-slasher-name = Slasher
ghost-role-information-slasher-description = Become the Slasher and complete the ritual aboard the shuttle.
ghost-role-information-slasher-rules = You are an antagonist. Terrorize the crew and complete your ritual objectives.

ent-ActionSlasherGainShroud = Vanish
    .desc = Fade from view. Activating this ability causes you to bleed. Overly hostile intent will cause you to return.
ent-ActionSlasherLoseShroud = Step Into View
    .desc = Voluntarily return to visibility.
ent-ActionSlasherRend = Rend
    .desc = Tear through an adjacent wall, window, or door with your supernatural strength.
ent-ActionSlasherPlaceMeathook = Plant Meathook
    .desc = Sink a meathook into the floor at a target location.
ent-ActionSlasherPlaceEffigy = Plant Effigy
    .desc = Place your shared blood effigy at a target location.
ent-ActionSlasherDarkStep = Dark Step
    .desc = Teleport through darkness to a distant location.
ent-ActionSlasherDarkHeal = Dark Heal
    .desc = Mend your wounds while standing in darkness.
ent-ActionSlasherLocateEffigy = Locate Effigy
    .desc = Manifest a ritual locator in a temporary pocket while your effigy still stands.
ent-ActionSlasherWeaponRecall = Weapon Recall
    .desc = Recall your signature weapon back to your hand.
ent-SlasherPlaceEffigyObjective = Place a blood effigy.
    .desc = Establish your ritual anchor by placing your effigy once.
ent-SlasherPlaceMeathooksObjective = Place 2 meat hooks.
    .desc = Set up 2 hooks to begin harvesting victims.
ent-SlasherFeedSoulFragmentsObjective = Feed soul fragments to your effigy.
    .desc = Insert enough fragments to complete your ritual.
ent-SlasherDoNotKillFlavorObjective = { slasher-objective-condition-do-not-kill-title }
    .desc = { slasher-objective-condition-do-not-kill-description }

slasher-vent-corpse-name = unidentified corpse

slasher-round-end-slasher-major = Slasher Major - The ritual was completed.
slasher-round-end-slasher-major-plural = Slasher Major - The ritual was completed.
slasher-round-end-crew-minor = Crew Minor - The Slasher was unable to complete the ritual.
slasher-round-end-crew-minor-plural = Crew Minor - The Slashers were unable to complete the ritual.
slasher-round-end-crew-major = Crew Major - The Slasher was defeated.
slasher-round-end-crew-major-plural = Crew Major - The Slashers were defeated.
slasher-round-end-list-start = Slasher identities:
slasher-round-end-list-entry = {$name} ({$username}) was a Slasher.

# Slasher hotbar actions
slasher-action-gain-shroud-name = Vanish
slasher-action-gain-shroud-desc = Fade from view. Activating this ability causes you to bleed. Overly hostile intent will cause you to return.
slasher-action-lose-shroud-name = Step Into View
slasher-action-lose-shroud-desc = Voluntarily return to visibility.
slasher-shroud-on = You fade into the background...
slasher-shroud-off = You step back into the foreground.
slasher-shroud-off-others = A figure enters view.
slasher-shroud-broken-by-flash = A bright light brings you into vision!
slasher-shroud-broken-by-flash-others = A figure is forced into view!

# Rend action
slasher-action-rend-name = Rend
slasher-action-rend-desc = Tear through an adjacent wall, window, or door with your supernatural strength.
slasher-rend-start = Strange forces start to rend through the obstacle!
slasher-rend-complete = The obstacle was completely destroyed!
slasher-rend-no-target = There is nothing here to rend.

# Slasher meat hook
slasher-meathook-unhook-denied = You cannot free victims from your own meathook.
slasher-meathook-harvest-success = You harvest a soul fragment.
slasher-meathook-harvest-blocked = This victim's soul cannot be harvested again yet.
slasher-meathook-harvest-empty-hand = You need enough free hands to harvest a soul fragment.
slasher-meathook-harvest-dead = The dead have no soul left to harvest.
slasher-meathook-harvest-invalid-target = You can only harvest from living victims or bodies that died in the last 3 minutes.
slasher-meathook-harvest-no-victim = There is no hooked victim to harvest from.
slasher-meathook-unhook-left-click = Use an empty hand to pull them off the hook.
slasher-meathook-unhook-right-click = [color=gray]As a slasher, right-click the hook to unhook the victim.[/color]
slasher-meathook-harvested-examine = [color=red]This person looks visibly drained and pale.[/color]
slasher-meathook-hook-invalid-target = You can only hook critical victims or bodies that died in the last 3 minutes.
slasher-meathook-verb-extract-soul = Extract Soul
slasher-soul-fragment-fades = The soul fragment slips from your grasp and dissolves into the aether.

# Meathook placement action
slasher-action-place-meathook-name = Plant Meathook
slasher-action-place-meathook-desc = Sink a meathook into the floor at a target location.
slasher-meathook-place-invalid = You can't plant a hook there.
slasher-meathook-place-depleted = You're out of meathooks.
slasher-meathook-place-too-close-effigy = The ritual resists this placement. Plant the hook at least {$distance} tiles from your effigy.
slasher-meathook-place-too-close-hook = The ritual resists this placement. Plant the hook at least {$distance} tiles from another meathook.
slasher-place-invalid-too-far = That placement is too far away. Move within {$distance} tiles.
slasher-place-invalid-no-grid = You must place that on station flooring.
slasher-place-invalid-space = You can't place that on space or empty tiles.
slasher-place-invalid-blocked = Something blocks that tile.
slasher-effigy-build-blocked = Something blocks that tile.

# Effigy placement and insertion
slasher-action-place-effigy-name = Plant Effigy
slasher-action-place-effigy-desc = Place your shared blood effigy at a target location.
slasher-action-locate-effigy-name = Locate Effigy
slasher-action-locate-effigy-desc = Manifest a ritual locator in a temporary pocket while your effigy still stands.
slasher-effigy-place-invalid = You can't plant the effigy there.
slasher-effigy-place-not-on-station = You must enter the station through the shuttle rift before planting your effigy.
slasher-effigy-place-no-rule = The ritual cannot begin right now.
slasher-effigy-place-already = Your ritual already has an effigy.
slasher-effigy-place-active = An active effigy already exists.
slasher-effigy-insert-need-fragment = You need a soul fragment to feed the effigy.
slasher-effigy-crackle-shift = The Effigy begins to crackle and shift.
slasher-effigy-insert-complete = The effigy is fully fed.
slasher-effigy-restore-begin = You begin channeling the fragment's energy to reconstitute the effigy...
slasher-effigy-restore-complete = The effigy reforms from the shadows. You may place it again.
slasher-effigy-revealed = The effigy becomes visible, and vulnerable!
slasher-effigy-damaged-warning = Your effigy is being attacked!
slasher-effigy-destroyed = Your effigy has been destroyed!
slasher-effigy-destroyed-others = The sense of dread that filled the air suddenly dissipates.
slasher-effigy-hide = The effigy fades back into the shadows.
anomaly-scanner-effigy-hidden = The scanner cannot lock onto this dormant signature.
anomaly-scanner-effigy-hidden-readout = Signature unstable. Re-scan while the target is revealed.
anomaly-scanner-effigy-countdown = Vulnerability window expires in: [color=crimson]{$seconds}s[/color]

# Effigy pulse effect: corrupted CentComm announcement
slasher-pulse-announcement-sender = ████████
slasher-pulse-announcement-1 = PRIORITY ALERT: Anomalous resonance detected aboard [STATION REDACTED]. All non-essential personnel should remain calm and avoid-- [TRANSMISSION LOST]
slasher-pulse-announcement-2 = CentComm telemetry has lost contact with [ERR: NULL] entity aboard your station. Last known biometric signature: [REDACTED]. Do not-- do not-- do not search for
slasher-pulse-announcement-3 = [PRIORITY ONE] Unknown signature traced to your station. Occupant count [ERROR]. You are not alone. Repeat: you are not al

slasher-pulse-fax-message-1 = PRIORITY AUTOMATED NOTICE: INTERNAL TRACKING SIGNALS INDICATE A NON-CATALOGUED ENTITY OPERATING WITHIN STATION BOUNDARIES. STAFF ARE ADVISED TO MAINTAIN VISUAL CONTACT WITH ALL CORRIDORS.
slasher-pulse-fax-message-2 = CENTRAL COMMAND RISK ADVISORY: IF YOU HEAR FOOTSTEPS WITH NO SOURCE, DO NOT INVESTIGATE. SECURE YOUR AREA, LOCK DOORS, AND AWAIT FURTHER INSTRUCTIONS.
slasher-pulse-fax-message-3 = INCIDENT DIRECTIVE: PERSONNEL COUNT DISCREPANCY DETECTED. THERE ARE MORE BIO-SIGNATURES THAN REGISTERED CREW. THIS MESSAGE IS NOT A DRILL.

# Dark Step action
slasher-action-dark-step-name = Dark Step
slasher-action-dark-step-desc = Channel briefly, then vanish into the shadows and reappear in a nearby dark location.
slasher-dark-step-start = You begin to melt into the darkness...
slasher-dark-step-success = You step through the dark.
slasher-dark-step-fail = There is nowhere dark enough nearby to step to.

# Dark Heal action
slasher-action-dark-heal-name = Dark Heal
slasher-action-dark-heal-desc = Mend your wounds, but only while you stand in darkness.
slasher-dark-heal-fail = It's too bright for your wounds to knit shut.
slasher-dark-heal-no-damage = You have nothing to mend.

# Weapon Recall action
slasher-action-weapon-recall-name = Recall Weapon
slasher-action-weapon-recall-desc = Mark a held weapon on first use, then recall it to your hand from anywhere on second use.

# Chainsaw
slasher-chainsaw-verb-start = Start chainsaw (no fuel needed)
slasher-chainsaw-verb-stop = Stop chainsaw
slasher-chainsaw-popup-started = The chainsaw roars to life.
slasher-chainsaw-popup-stopped = The chainsaw winds down.
slasher-chainsaw-activate-unwielded = You need both hands on the chainsaw before you can start it (fuel is not required).

# Death and maze teleport
slasher-death-mist = Dark mists pour from your wounds as you fall...
slasher-maze-arrival = You wake somewhere dark and unfamiliar. Find your way back.

# Ghost blocking
slasher-ghost-blocked-crit = Your spirit cannot pass while your body still draws breath, the entity has plans for you yet.

# Slasher gear store
slasher-gear-window-title = Slasher's Gear
slasher-gear-window-description = Pick {$maxCount} cosmetic set from the bag.

slasher-gear-set-clown-name = Clown Set
slasher-gear-set-clown-description = Includes: bloody white clown gloves, slasher clown voice mask, jumpsuit, coat, and clown shoes.

slasher-gear-set-griffy-name = Griffy Set
slasher-gear-set-griffy-description = Includes: griffy head and griffy suit.

slasher-gear-set-captain-name = Captain Set
slasher-gear-set-captain-description = Includes: slasher captain cap, Slasher's Captain Carapace, Slasher captain's jumpsuit, bloody captain gloves, and slasher's jump boots.

slasher-gear-set-spaceman-name = Spaceman Set
slasher-gear-set-spaceman-description = Includes: slasher spaceman helmet, mask, jumpsuit, EVA suit, advanced magboots, gloves, and a quantum air tank.
