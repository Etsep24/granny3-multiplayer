using System.Collections;
using UnityEngine;
using Granny3OSP.UI;

public class PickRay : MonoBehaviour
{
    [Header("General")]
    public GameObject Button;
    public GameObject Ring;
    public GameObject Drop1;
    public GameObject Player;

    [Header("Raycasting & Drop")]
    public float RaycastDis = 3.2f;
    public float RaycastCheckItemDis = 2.5f;
    public bool CanDropDis = true;
    public float DropForceItem = 3.5f;
    public Transform DropP;

    [Header("Systems")]
    public PlayerStatus PlayerStatus;
    public WindowJumping WJ;
    public Escapes Escapes;

    [Header("Slingshot")]
    public GameObject ShootT;
    public Transform PosShootStone;
    public float ShootSpeed = 32f;
    public float StoneAmount = 3f;
    public GameObject Stone1;
    public GameObject Stone2;
    public GameObject Stone3;
    public GameObject stoneShoot;
    public AudioClip stoneShootSFX;
    public AudioClip reloadSlingSFX;

    [Header("Grenade")]
    public GameObject ThrowG;
    public GameObject LethalGrenade;
    public Transform PosThrowGrenade;
    public float SpeedForceThrowGrenade = 14f;

    [Header("Book")]
    public GameObject BlastT;
    public GameObject MagicBlast;
    public ParticleSystem electricBook;
    public Animation bookAnim;
    public Transform PosShootBlast;
    public Transform PosShootBlastCrouch;
    public GameObject boxColliderOldBook;
    public GameObject boxColliderNewBook;
    public bool hasSoul;
    public float SpeedForceBlast = 25f;

    [Header("Baton")]
    public GameObject batonHand;
    public GameObject AttackT;
    public float distanceAttack = 2.6f;
    public AudioClip hitBaton;
    public GameObject effectHit;

    [Header("Shotgun/s")]
    public GameObject ShootB2;
    public float ImpactS2 = 25f;
    public GameObject MuzzleFront;
    public float Gun2RayDistance = 30f;
    public Transform RayShoot2;
    public float AmmoAmount;
    public Transform ShotgunHandMain;
    public Transform ShotgunHandPipes;
    public Vector3 ShotgunHandMain_ZeroPos;
    public Vector3 ShotgunHandMain_ZeroRot;
    public AudioClip EmptyGun;
    public Animation ShootHead;
    public GameObject BloodEffect;
    public GameObject ExplosionGas;
    public bool IsPOWER;
    public GameObject MoreAmmo;

    [Header("UI Others")]
    public GameObject lockPickUIUsing;
    public GameObject AmmoCounterUI;
    public GameObject AmmoUI1;
    public GameObject AmmoUI2;

    [Header("Objects Prefabs & Others")]
    public GameObject slingShotHand;
    public Animation slingShotAnim;
    public GameObject ShotgunPickHand;
    public GameObject H_DSH;
    public GameObject H_GRE;
    public GameObject H_GRVAS;
    public GameObject H_PAVAS;
    public GameObject H_CO;
    public GameObject H_MOM;
    public GameObject H_BOX1;
    public GameObject H_MAT;
    public GameObject H_BOOK;
    public GameObject ShotgunDrop;
    public GameObject ImpactLord;

    [Header("Text Items")]
    public GameObject T_HighlightItem;
    public GameObject T_NeedShit;
    public string stoneTextHighlight = "Stone";

    [Header("Sound effects")]
    public AudioClip PickUp;
    public AudioClip ImpactSound;

    [Header("Other Important Components")]
    public bool buttonClicked;
    public bool buttonClicked2;
    public EnemyController EnemyControl;
    public EscapeRouteChecks ERC;
    public DiskLogic DL;
    public Inventory Inventory;
    public CrowChimney CC;
    public BalloonLogic BL;
    public Days dayStuff;
    public LayerMask GunLayers;
    public LayerMask DropDistanceCheckLayers;
    public GameObject Noisy1;
    public GameObject Noisy2;
    public LayerMask LayersIncluded;
    public GameObject LockPickUI;
    public GameObject doorCollisionLockPick;
    public GameObject coconutInPlace;
    public GameObject momInPlace;
    public bool vase1Filled;
    public bool vase2Filled;
    public bool placedCoconut;
    public bool pickedCoco;
    public bool pickedMom;
    public bool pickedBook;
    public bool pickedSling;
    public bool shotWithSling;
    public TrainDoor tDoors1;
    public TrainDoor tDoors2;
    public GameObject highlightBalloonSpot;

    [Header("KeyCodes")]
    public KeyCode MainInteract = KeyCode.E;
    public KeyCode DropKey = KeyCode.Space;
    public KeyCode ShootKey = KeyCode.Mouse0;

    private AudioSource _audio;
    private bool _slingCooldown;
    private Coroutine _needHintRoutine;
    private RaycastHit _currentHit;
    private bool _hasHit;
    private LockPickRay _lockPickRay;
    private CashRegisterPuzzle _cashRegisterPuzzle;

    private static readonly (string Token, string ItemName)[] ItemNameAliases =
    {
        ("IntenseCoin", "IntenseCoin"),
        ("GoldCoin", "Coin"),
        ("PadlockKey", "PDKey"),
        ("WeaponKey", "WPKey"),
        ("ElectricSwitch", "ElecSwitch"),
        ("HotAirBalloonPackage_1", "BalloonPack1"),
        ("HotAirBalloonPackage_2", "BalloonPack2"),
        ("HotAirBalloonPackage_3", "BalloonPack3"),
        ("SubmarineAccessKey", "SubKey"),
        ("SecurityRelay", "SecRelay"),
        ("FrictionLocBaton", "Baton"),
        ("SubmarineLever", "SubLever"),
        ("HandwheelSubmarine", "Handwheel"),
        ("GasValve", "Valve"),
        ("PaintingCastle", "Painting"),
        ("CastleFigure", "Castle"),
        ("GeneratorCable", "Cable"),
        ("GateFuse", "Fuse"),
        ("VaseGrannyTop", "Vase"),
        ("VaseDown", "Vase"),
        ("VaseGrandpaTop", "Vase2"),
        ("SlendrinaMomHeadOnly", "SlendrinasMother"),
        ("MomBodyInCell", "SlendrinasMother"),
        ("MomBody", "SlendrinasMother")
    };

    private void Start()
    {
        _audio = GetComponent<AudioSource>();
        if (Inventory == null) Inventory = Object.FindFirstObjectByType<Inventory>();
        if (ERC == null) ERC = Object.FindFirstObjectByType<EscapeRouteChecks>();
        if (BL == null) BL = Object.FindFirstObjectByType<BalloonLogic>();
        SyncKeyBindings();
    }

    private void SyncKeyBindings()
    {
        MainInteract = GameSettingsKeys.GetKeyCode(GameSettingsKeys.PrimaryKey, KeyCode.E);
        DropKey = GameSettingsKeys.GetKeyCode(GameSettingsKeys.DropKey, KeyCode.Space);
        ShootKey = GameSettingsKeys.GetKeyCode(GameSettingsKeys.WeaponKey, KeyCode.Mouse0);
    }

    private void Update()
    {
        if (Paused.IsPaused) return;
        if (PlayerStatus != null && (PlayerStatus.Killed || PlayerStatus.IsJumpscared)) return;
        if (dayStuff != null && dayStuff.WakingUp) return;

        SyncKeyBindings();
        UpdateWeaponHUD();
        HandleWeaponActions();
        ScanInteractables();

        if (Input.GetKeyDown(DropKey))
            CheckItemDropping();
    }

    private void UpdateWeaponHUD()
    {
        bool holdingShotgun = ShotgunPickHand != null && ShotgunPickHand.activeInHierarchy;
        bool holdingSlingshot = slingShotHand != null && slingShotHand.activeInHierarchy;
        bool holdingBaton = batonHand != null && batonHand.activeInHierarchy;
        bool holdingBook = H_BOOK != null && H_BOOK.activeInHierarchy;
        bool holdingGrenade = H_GRE != null && H_GRE.activeInHierarchy;

        var hud = GameHUDController.Instance;
        if (hud != null)
        {
            hud.SetAmmoUI(holdingShotgun, Mathf.RoundToInt(AmmoAmount));
            hud.SetStoneUI(holdingSlingshot ? Mathf.RoundToInt(StoneAmount) : 0);

            string keyLabel = ShootKey.ToString();
            if (holdingShotgun) hud.SetWeaponPrompt("Gun", keyLabel);
            else if (holdingSlingshot) hud.SetWeaponPrompt("Slingshot", keyLabel);
            else if (holdingBaton) hud.SetWeaponPrompt("Baton", keyLabel);
            else if (holdingBook && hasSoul) hud.SetWeaponPrompt("Book", keyLabel);
            else if (holdingGrenade) hud.SetWeaponPrompt("Grenade", keyLabel);
            else hud.SetWeaponPrompt("", keyLabel);
        }

        if (Stone1 != null) Stone1.SetActive(StoneAmount >= 1f);
        if (Stone2 != null) Stone2.SetActive(StoneAmount >= 2f);
        if (Stone3 != null) Stone3.SetActive(StoneAmount >= 3f);

        if (PlayerStatus != null)
            PlayerStatus.HasTeddy = Inventory != null && Inventory.IsHolding("Teddy");
    }

    private void HandleWeaponActions()
    {
        if (!Input.GetKeyDown(ShootKey) && !buttonClicked) return;
        buttonClicked = false;

        if (ShotgunPickHand != null && ShotgunPickHand.activeInHierarchy)
        {
            ShootGun2();
        }
        else if (slingShotHand != null && slingShotHand.activeInHierarchy && !_slingCooldown)
        {
            ShootSlingshot();
        }
        else if (batonHand != null && batonHand.activeInHierarchy)
        {
            AttackBaton();
        }
        else if (H_BOOK != null && H_BOOK.activeInHierarchy && hasSoul)
        {
            FireMagicBook();
        }
        else if (H_GRE != null && H_GRE.activeInHierarchy)
        {
            ThrowGrenade();
        }
    }

    private void ScanInteractables()
    {
        float dist = RaycastDis > 0f ? RaycastDis : 3.2f;
        int mask = LayersIncluded.value != 0 ? LayersIncluded.value : ~0;
        _hasHit = Physics.Raycast(transform.position, transform.forward, out _currentHit, dist, mask);

        bool canPick = false;
        string highlight = "";
        bool interactPressed = Input.GetKeyDown(MainInteract) || buttonClicked2;
        buttonClicked2 = false;

        if (_hasHit)
        {
            GameObject go = _currentHit.collider.gameObject;
            string goName = go.name;

            if (_currentHit.collider.CompareTag("shotgun"))
            {
                canPick = true;
                highlight = "Double barrel shotgun";
                if (interactPressed)
                    PickShooty(_currentHit.collider.gameObject);
            }
            else if (_currentHit.collider.CompareTag("ammo"))
            {
                canPick = true;
                highlight = "Shotgun ammo";
                if (interactPressed && AmmoAmount < 2f)
                {
                    AmmoAmount = 2f;
                    _currentHit.collider.gameObject.SetActive(false);
                    if (_audio != null && PickUp != null) _audio.PlayOneShot(PickUp);
                }
            }
            else if (goName.Equals("LockpickOnTheGround", System.StringComparison.OrdinalIgnoreCase))
            {
                canPick = true;
                highlight = "Lockpick";
                if (interactPressed)
                {
                    if (_lockPickRay == null) _lockPickRay = Object.FindFirstObjectByType<LockPickRay>();
                    _lockPickRay?.GrantLockpick();
                    go.SetActive(false);
                    if (_audio != null && PickUp != null) _audio.PlayOneShot(PickUp);
                }
            }
            else if (IsStonePickable(go))
            {
                canPick = true;
                highlight = string.IsNullOrEmpty(stoneTextHighlight) ? "Stone" : stoneTextHighlight;
                if (interactPressed && StoneAmount < 3f)
                {
                    StoneAmount += 1f;
                    go.SetActive(false);
                    if (_audio != null && PickUp != null) _audio.PlayOneShot(PickUp);
                }
            }
            else
            {
                ItemDefs def = MatchItemDef(go);
                if (def != null)
                {
                    canPick = true;
                    highlight = string.IsNullOrEmpty(def.textHighlighted) ? def.itemName : def.textHighlighted;
                    if (interactPressed)
                    {
                        DropShotgunIfHolding();
                        if (slingShotHand != null) slingShotHand.SetActive(false);
                        Inventory.PickupItem(def.itemName, go);
                        OnSpecialItemPicked(def.itemName);
                    }
                }
                else if (TryCheckWorldInteraction(go, out highlight, false))
                {
                    canPick = true;
                    if (interactPressed)
                        TryCheckWorldInteraction(go, out highlight, true);
                }
            }
        }

        if (PlayerInteraction.Instance != null)
        {
            PlayerInteraction.Instance.IsHoveringItem = canPick;
            PlayerInteraction.Instance.ActiveItemHighlight = highlight;
        }

        GameHUDController.Instance?.SetItemHighlight(highlight);
        bool doorHover = PlayerInteraction.Instance != null && PlayerInteraction.Instance.IsHoveringDoorOrInteractable;
        bool climbHover = PlayerInteraction.Instance != null && PlayerInteraction.Instance.IsHoveringClimb;
        GameHUDController.Instance?.SetReticleState(doorHover, canPick, climbHover);
    }

    private static bool IsStonePickable(GameObject go)
    {
        if (go.GetComponent<StoneLogic>() != null) return true;
        string n = go.name;
        if (n.Equals("StoneReadySlingshotHand", System.StringComparison.OrdinalIgnoreCase)) return true;
        return go.layer == 7 && n.IndexOf("Stone", System.StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private ItemDefs FindItemDefByName(string itemName)
    {
        if (Inventory == null || Inventory.ItemDefs == null || string.IsNullOrEmpty(itemName)) return null;
        foreach (var def in Inventory.ItemDefs)
        {
            if (def != null && !string.IsNullOrEmpty(def.itemName) &&
                def.itemName.Equals(itemName, System.StringComparison.OrdinalIgnoreCase))
                return def;
        }
        return null;
    }

    private ItemDefs MatchItemDef(GameObject go)
    {
        if (Inventory == null || Inventory.ItemDefs == null || go == null) return null;
        string n = go.name;

        // Placement triggers, locks, and preset containers are never directly pickable.
        if (n.IndexOf("Collider", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
            n.IndexOf("Trigger", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
            n.IndexOf("Preset", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
            n.IndexOf("SpotReposition", System.StringComparison.OrdinalIgnoreCase) >= 0)
            return null;

        for (int i = 0; i < ItemNameAliases.Length; i++)
        {
            if (n.IndexOf(ItemNameAliases[i].Token, System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                var mapped = FindItemDefByName(ItemNameAliases[i].ItemName);
                if (mapped != null) return mapped;
            }
        }

        var seedData = go.GetComponent<ItemSeedData>() ?? (go.layer == 7 ? go.GetComponentInParent<ItemSeedData>() : null);
        if (seedData != null && !string.IsNullOrEmpty(seedData.itemName))
        {
            var seedDef = FindItemDefByName(seedData.itemName);
            if (seedDef != null) return seedDef;
        }

        bool isPickableBody = go.layer == 7 || go.GetComponent<Rigidbody>() != null;
        if (!isPickableBody) return null;
        if (n.IndexOf("Lock", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
            n.IndexOf("Hand", System.StringComparison.OrdinalIgnoreCase) >= 0)
            return null;

        ItemDefs bestMatch = null;
        int bestLen = 0;
        foreach (var def in Inventory.ItemDefs)
        {
            if (def == null || string.IsNullOrEmpty(def.itemName)) continue;
            if (n.IndexOf(def.itemName, System.StringComparison.OrdinalIgnoreCase) >= 0 && def.itemName.Length > bestLen)
            {
                bestMatch = def;
                bestLen = def.itemName.Length;
            }
        }
        return bestMatch;
    }

    private void OnSpecialItemPicked(string itemName)
    {
        if (itemName.Equals("Coconut", System.StringComparison.OrdinalIgnoreCase)) pickedCoco = true;
        if (itemName.Equals("SlendrinasMother", System.StringComparison.OrdinalIgnoreCase)) pickedMom = true;
        if (itemName.Equals("Book", System.StringComparison.OrdinalIgnoreCase)) pickedBook = true;
        if (itemName.Equals("Slingshot", System.StringComparison.OrdinalIgnoreCase)) pickedSling = true;
    }

    private bool TryCheckWorldInteraction(GameObject go, out string prompt, bool execute)
    {
        prompt = "";

        if (WJ != null && (go == WJ.windowOld || go == WJ.windowBroken || go == WJ.windowCollision ||
                           go.name == "SubwayCrowbarRoomWindow" || go.name == "SubwayCrowbarRoomCollisionWindowGlass"))
        {
            if (!WJ.canJump)
            {
                prompt = "Pry window";
                if (execute)
                {
                    if (Inventory != null && Inventory.IsHolding("Crowbar"))
                        WJ.DestroyWindow();
                    else
                        TimedTextInitiate("I need a crowbar");
                }
            }
            else
            {
                prompt = "Jump through window";
                if (execute)
                    WJ.JumpInside();
            }
            return true;
        }

        if (go.name == "TurnOnFlameCollision" && BL != null)
        {
            prompt = "Turn on burner";
            if (execute)
                BL.TurnOnBurner(this);
            return true;
        }

        var ticketBot = go.GetComponentInParent<TicketControlBot>();
        if (ticketBot != null && !ticketBot.dead && !ticketBot.gaveTicket)
        {
            bool hasTicket = PlayerStatus != null && PlayerStatus.HasTrainTicket;
            prompt = hasTicket ? "Give train ticket" : "Ticket robot";
            if (execute)
            {
                if (hasTicket)
                {
                    PlayerStatus.ConsumeTrainTicket();
                    ticketBot.GiveTicket();
                }
                else
                {
                    TimedTextInitiate("I need a train ticket");
                }
            }
            return true;
        }

        var puzzle = go.GetComponent<RegPuzzle>() ?? go.GetComponentInParent<RegPuzzle>();
        if (puzzle != null && puzzle.enabled)
        {
            prompt = "Interact";
            if (execute) puzzle.Interacted();
            return true;
        }

        var interactive = go.GetComponent<Interactive>() ?? go.GetComponentInParent<Interactive>();
        if (interactive != null && interactive.enabled)
        {
            prompt = interactive.gameObject.name;
            if (execute)
            {
                if (interactive.gameObject.name == "PaperNumberPadCashRegister")
                {
                    if (_cashRegisterPuzzle == null)
                        _cashRegisterPuzzle = Object.FindFirstObjectByType<CashRegisterPuzzle>();
                    _cashRegisterPuzzle?.ShowPaperCodeOnHUD();
                }
                else if (interactive.gameObject.name == "TrainTicket")
                {
                    PlayerStatus?.GrantTrainTicket();
                    interactive.gameObject.SetActive(false);
                }
                interactive.Interacted();
            }
            return true;
        }

        if (go.name == "PaperNumberPadCashRegister")
        {
            prompt = "Cash register note";
            if (execute)
            {
                if (_cashRegisterPuzzle == null)
                    _cashRegisterPuzzle = Object.FindFirstObjectByType<CashRegisterPuzzle>();
                _cashRegisterPuzzle?.ShowPaperCodeOnHUD();
            }
            return true;
        }

        var coco = go.GetComponent<CocoCut>() ?? go.GetComponentInParent<CocoCut>();
        if (coco != null)
        {
            prompt = "Coconut cutter";
            if (execute)
            {
                if (Inventory != null && Inventory.IsHolding("Coconut"))
                {
                    Inventory.ConsumeHeldItem();
                    coco.UseGuillotine();
                }
                else TimedTextInitiate("I need a coconut");
            }
            return true;
        }

        var melon = go.GetComponent<MelonContainItem>() ?? go.GetComponentInParent<MelonContainItem>();
        if (melon != null)
        {
            prompt = "Cut";
            if (execute)
            {
                if (Inventory != null && Inventory.IsHolding("Crowbar"))
                    melon.OpenMelon();
                else TimedTextInitiate("I need something sharp");
            }
            return true;
        }

        var cash = go.GetComponent<CashRegisterPuzzle>() ?? go.GetComponentInParent<CashRegisterPuzzle>();
        if (cash != null)
        {
            prompt = "Cash register";
            if (execute)
            {
                if (Inventory != null && Inventory.IsHolding("Coin"))
                {
                    Inventory.ConsumeHeldItem();
                    cash.InsertCoin();
                }
                else TimedTextInitiate("I need a coin");
            }
            return true;
        }

        string name = go.name;
        if (name == "VasePlacementCollider1" || name == "VasePlacementCollider2")
        {
            prompt = "Place vase";
            if (execute)
            {
                bool v1 = name == "VasePlacementCollider1";
                string req = v1 ? "Vase" : "Vase2";
                if (Inventory != null && Inventory.IsHolding(req))
                {
                    Inventory.ConsumeHeldItem();
                    if (v1)
                    {
                        vase1Filled = true;
                        if (DL != null)
                        {
                            DL.vaseGrannyFilled = true;
                            if (DL.vaseGranny != null) DL.vaseGranny.SetActive(true);
                        }
                    }
                    else
                    {
                        vase2Filled = true;
                        if (DL != null)
                        {
                            DL.vaseGrandpaFilled = true;
                            if (DL.vaseGrandpa != null) DL.vaseGrandpa.SetActive(true);
                        }
                    }
                }
                else TimedTextInitiate("I need the missing vase");
            }
            return true;
        }

        if (name == "PlaceBasketCollision" && BL != null)
        {
            prompt = "Place part";
            if (execute) BL.TryPlaceFromInventory(Inventory, this);
            return true;
        }

        if (name == "BookPlaceNoMagicCollider" && pickedBook && !hasSoul)
        {
            prompt = "Capture soul";
            if (execute) CaptureSoulBook();
            return true;
        }

        return false;
    }

    public void PickShooty()
    {
        if (_hasHit && _currentHit.collider != null)
            PickShooty(_currentHit.collider.gameObject);
    }

    public void PickShooty(GameObject worldShotgun)
    {
        Inventory?.DropLogic();
        if (worldShotgun != null) worldShotgun.SetActive(false);
        if (ShotgunPickHand != null) ShotgunPickHand.SetActive(true);
        if (AmmoAmount <= 0f) AmmoAmount = 2f;
        if (_audio != null && PickUp != null) _audio.PlayOneShot(PickUp);
    }

    public void ShootGun2()
    {
        if (AmmoAmount <= 0f)
        {
            if (_audio != null && EmptyGun != null) _audio.PlayOneShot(EmptyGun);
            return;
        }

        AmmoAmount -= 1f;
        if (MuzzleFront != null) MuzzleFront.SetActive(true);
        if (ShootHead != null) ShootHead.Play();
        SoundTrigger.SpawnNoise(Noisy1, transform.position, Quaternion.identity);

        Vector3 origin = RayShoot2 != null ? RayShoot2.position : transform.position;
        Vector3 dir = RayShoot2 != null ? RayShoot2.forward : transform.forward;
        int mask = GunLayers.value != 0 ? GunLayers.value : ~0;

        if (Physics.Raycast(origin, dir, out RaycastHit hit, Gun2RayDistance > 0f ? Gun2RayDistance : 35f, mask))
        {
            var granny = hit.collider.GetComponentInParent<AI_Granny>();
            if (granny != null) { EnemyControl?.GrannyDeathS(0, false); if (BloodEffect != null) Instantiate(BloodEffect, hit.point, Quaternion.identity); return; }

            var grandpa = hit.collider.GetComponentInParent<AI_Grandpa>();
            if (grandpa != null) { EnemyControl?.GrandpaDeathS(0, false); if (BloodEffect != null) Instantiate(BloodEffect, hit.point, Quaternion.identity); return; }

            var alli = hit.collider.GetComponentInParent<AI_Alligator>();
            if (alli != null) { alli.HurtAlligatorWeapon(); return; }

            var crow = hit.collider.GetComponentInParent<CrowChimney>();
            if (crow != null) { crow.KillAssBird(); return; }

            var bot = hit.collider.GetComponentInParent<TicketControlBot>();
            if (bot != null) { bot.DeathUponRobot(); return; }

            var fbot = hit.collider.GetComponentInParent<FacilityBot>();
            if (fbot != null) { fbot.DeathUponRobot(); return; }

            var gas = hit.collider.GetComponentInParent<GasExplosion>();
            if (gas != null) { gas.ExplodeGas(); return; }

            var prop = hit.collider.GetComponentInParent<PropaneExplosion>();
            if (prop != null) { prop.Boom(); return; }

            if (hit.rigidbody != null)
                hit.rigidbody.AddForce(dir * ImpactS2, ForceMode.Impulse);
        }
    }

    private void ShootSlingshot()
    {
        if (StoneAmount <= 0f)
        {
            TimedTextInitiate("I need a stone");
            return;
        }
        StoneAmount -= 1f;
        shotWithSling = true;
        _slingCooldown = true;

        if (slingShotAnim != null && slingShotAnim.GetClip("slingshotShoot") != null)
            slingShotAnim.Play("slingshotShoot");
        if (_audio != null && stoneShootSFX != null)
            _audio.PlayOneShot(stoneShootSFX);

        if (stoneShoot != null)
        {
            Vector3 sp = PosShootStone != null ? PosShootStone.position : transform.position + transform.forward * 0.5f;
            Quaternion rot = PosShootStone != null ? PosShootStone.rotation : transform.rotation;
            GameObject proj = Instantiate(stoneShoot, sp, rot);
            if (proj.TryGetComponent<StoneEnhanced>(out var se))
                se.isProjectile = true;
            var rb = proj.GetComponent<Rigidbody>();
            if (rb != null)
                rb.AddForce(transform.forward * ShootSpeed, ForceMode.Impulse);
        }

        StartCoroutine(TimerResetSling());
    }

    public void AttackBaton()
    {
        if (batonHand == null) return;
        var anim = batonHand.GetComponent<Animation>();
        if (anim != null && anim.GetClip("batonHit") != null)
            anim.Play("batonHit");

        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, distanceAttack > 0f ? distanceAttack : 2.6f))
        {
            if (_audio != null && hitBaton != null) _audio.PlayOneShot(hitBaton);
            if (effectHit != null) Instantiate(effectHit, hit.point, Quaternion.LookRotation(hit.normal));

            var granny = hit.collider.GetComponentInParent<AI_Granny>();
            if (granny != null) granny.dizzy = true;
            var grandpa = hit.collider.GetComponentInParent<AI_Grandpa>();
            if (grandpa != null) grandpa.dizzy = true;
            var bot = hit.collider.GetComponentInParent<TicketControlBot>();
            if (bot != null) bot.DeathUponRobot();
            var fbot = hit.collider.GetComponentInParent<FacilityBot>();
            if (fbot != null) fbot.DeathUponRobot();
        }
    }

    private void FireMagicBook()
    {
        if (MagicBlast == null) return;
        hasSoul = false;
        if (electricBook != null) electricBook.Stop();
        if (bookAnim != null && bookAnim.GetClip("BookBlast") != null)
            bookAnim.Play("BookBlast");

        Transform sp = PosShootBlast != null ? PosShootBlast : transform;
        GameObject blast = Instantiate(MagicBlast, sp.position, sp.rotation);
        var rb = blast.GetComponent<Rigidbody>();
        if (rb != null)
            rb.AddForce(transform.forward * SpeedForceBlast, ForceMode.Impulse);

        if (boxColliderOldBook != null) boxColliderOldBook.SetActive(true);
        if (boxColliderNewBook != null) boxColliderNewBook.SetActive(false);
    }

    private void ThrowGrenade()
    {
        if (LethalGrenade == null) return;
        Inventory?.ConsumeHeldItem();
        if (H_GRE != null) H_GRE.SetActive(false);
        Vector3 sp = PosThrowGrenade != null ? PosThrowGrenade.position : transform.position + transform.forward * 0.5f;
        GameObject g = Instantiate(LethalGrenade, sp, Quaternion.identity);
        var rb = g.GetComponent<Rigidbody>();
        if (rb != null)
            rb.AddForce(transform.forward * SpeedForceThrowGrenade, ForceMode.Impulse);
    }

    private IEnumerator TimerResetSling()
    {
        yield return new WaitForSeconds(0.55f);
        if (slingShotAnim != null && slingShotAnim.GetClip("slingshotReload") != null)
            slingShotAnim.Play("slingshotReload");
        if (_audio != null && reloadSlingSFX != null)
            _audio.PlayOneShot(reloadSlingSFX);
        yield return new WaitForSeconds(0.45f);
        _slingCooldown = false;
    }

    public void CaptureSoulBook()
    {
        hasSoul = true;
        if (electricBook != null) electricBook.Play();
        if (boxColliderOldBook != null) boxColliderOldBook.SetActive(false);
        if (boxColliderNewBook != null) boxColliderNewBook.SetActive(true);
        StartCoroutine(TimerTextSoulStatus());
    }

    private IEnumerator TimerTextSoulStatus()
    {
        TimedTextInitiate("Captured soul");
        yield return new WaitForSeconds(2.5f);
        TurnOffItemTexts();
    }

    public void DeathAction()
    {
        OffHoldingItemLogic();
        TurnOffItemTexts();
    }

    private bool DropShotgunIfHolding()
    {
        if (ShotgunPickHand == null || !ShotgunPickHand.activeInHierarchy) return false;
        ShotgunPickHand.SetActive(false);
        if (ShotgunDrop != null)
        {
            Vector3 pos = DropP != null ? DropP.position : transform.position + transform.forward * 0.8f;
            GameObject s = Instantiate(ShotgunDrop, pos, Quaternion.identity);
            var rb = s.GetComponent<Rigidbody>();
            if (rb != null) rb.AddForce(transform.forward * DropForceItem, ForceMode.Impulse);
        }
        GameHUDController.Instance?.SetAmmoUI(false, 0);
        return true;
    }

    public void CheckItemDropping()
    {
        if (DropShotgunIfHolding())
            return;

        if (slingShotHand != null && slingShotHand.activeInHierarchy)
        {
            slingShotHand.SetActive(false);
        }

        Inventory?.DropLogic();
    }

    public void FellObjectDining()
    {
        SoundTrigger.SpawnNoise(Noisy1, transform.position, Quaternion.identity);
    }

    public void FellObjectMoat()
    {
        SoundTrigger.SpawnNoise(Noisy2, transform.position, Quaternion.identity);
    }

    public void OffHoldingItemLogic()
    {
        if (ShotgunPickHand != null) ShotgunPickHand.SetActive(false);
        if (slingShotHand != null) slingShotHand.SetActive(false);
        if (batonHand != null) batonHand.SetActive(false);
        if (H_BOOK != null) H_BOOK.SetActive(false);
        if (H_GRE != null) H_GRE.SetActive(false);
        Inventory?.ConsumeHeldItem();
        GameHUDController.Instance?.SetAmmoUI(false, 0);
        GameHUDController.Instance?.SetStoneUI(0);
        GameHUDController.Instance?.SetDropPrompt(false);
        GameHUDController.Instance?.SetWeaponPrompt("", ShootKey.ToString());
    }

    public void TimedTextInitiate(string t)
    {
        if (_needHintRoutine != null) StopCoroutine(_needHintRoutine);
        _needHintRoutine = StartCoroutine(ShowNeedHintRoutine(t));
    }

    private IEnumerator ShowNeedHintRoutine(string t)
    {
        GameHUDController.Instance?.SetNeedHint(t);
        yield return new WaitForSeconds(2.5f);
        GameHUDController.Instance?.SetNeedHint("");
        _needHintRoutine = null;
    }

    public void StopSetOfTexts()
    {
        if (_needHintRoutine != null) StopCoroutine(_needHintRoutine);
        TurnOffItemTexts();
    }

    public void TurnOffItemTexts()
    {
        GameHUDController.Instance?.SetNeedHint("");
        GameHUDController.Instance?.SetItemHighlight("");
    }
}
