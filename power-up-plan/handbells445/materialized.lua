local squadPetMods = { [21463] = { [160] = -1200, [370] = 12 }, [21372] = { [160] = -1000 } }

local handbells = {}
local DUNNA = 21372
local COOLDOWN = 'AltonisDunnaWard445'

function handbells.squadPotency(player)
    local highest = 0
    for slot = xi.slot.MAIN, xi.slot.BACK do
        local item = player:getEquippedItem(slot)
        if item and item:getReqLvl() <= player:getMainLvl() then
            highest = math.max(highest, item:getMod(xi.mod.GEOMANCY_BONUS))
        end
    end
    return highest
end

function handbells.onPlacement(player, luopan)
    local item = player:getEquipID(xi.slot.RANGED)
    local owner = player
    local key = COOLDOWN
    if player:isSquadMate() then
        owner = player:getMaster()
        key = key .. '_' .. player:getLocalVar('SQUAD_ID')
        -- Squad equipment applies the item modifiers but does not load item_mods_pet.
        local bell = squadPetMods[item]
        local equipment = player:getEquippedItem(xi.slot.RANGED)
        if bell and equipment and equipment:getReqLvl() <= player:getMainLvl() then
            for mod, value in pairs(bell) do
                luopan:addMod(mod, value)
            end
        end
    end

    if item ~= DUNNA or player:getMainLvl() < 75 or
        type(GetAltonisWorld) ~= 'function' or GetAltonisWorld() < 4 or
        not owner or owner:getObjType() ~= xi.objType.PC or luopan:hasStatusEffect(xi.effect.STONESKIN) then
        return
    end

    local now = GetSystemTime()
    if owner:getCharVar(key) <= now and luopan:addStatusEffect(xi.effect.STONESKIN, {
        power = math.floor(luopan:getMaxHP() * 0.30),
        duration = 30,
        origin = player,
        subPower = DUNNA,
    }) then
        owner:setCharVar(key, now + 90, now + 90)
    end
end

function handbells.onUnequip(player)
    local pet = player:getPet()
    local effect = pet and pet:getStatusEffect(xi.effect.STONESKIN)
    if effect and effect:getSubPower() == DUNNA and effect:getOriginID() == player:getID() then
        pet:delStatusEffectSilent(xi.effect.STONESKIN)
    end
end

return handbells
