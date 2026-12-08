
local function geomancer(id)
    local player = xi.test.world:spawnPlayer({
        zone = xi.zone.BEAUCEDINE_GLACIER_S, job = xi.job.GEO, level = 75,
    })
    player:capAllSkills()
    player:addItem(id)
    player:equipItem(id, nil, xi.slot.RANGED)
    assert(player:getEquipID(xi.slot.RANGED) == id, 'bell failed to equip')
    return player
end

local function place(caster, target)
    xi.job_utils.geomancer.spawnLuopan(caster, target, {
        getID = function() return xi.magic.spell.GEO_REFRESH end,
        getMPCost = function() return 40 end,
    })
    return assert(caster:getPet(), 'Luopan failed to spawn')
end

describe('Altonis GEO handbells', function()
    it('loads every bell level and player modifier from the sealed payload', function()
        local expected = {
            [21460] = { 1, { [5] = 30, [124] = 5, [296] = 15 } },
            [21461] = { 1, { [5] = 8, [124] = 2, [960] = 45 } },
            [21462] = { 40, { [5] = 25, [124] = 10, [961] = 3, [170] = 12, [30] = 25 } },
            [21463] = { 70, { [5] = 40, [124] = 15, [961] = 5 } },
            [21372] = FIXTURE_ERA >= 4 and { 75, { [124] = 45, [961] = 8 } } or
                { 99, { [124] = 18, [961] = 5 } },
        }
        for id, bell in pairs(expected) do
            local item = GetReadOnlyItem(id)
            assert(item:getReqLvl() == bell[1], 'Wrong level for bell ' .. id)
            for mod, value in pairs(bell[2]) do
                assert(item:getMod(mod) == value, 'Wrong mod ' .. mod .. ' for bell ' .. id)
            end
        end
    end)

    it('applies Nepote protection and Regen to a freshly placed Luopan', function()
        local player = geomancer(21463)
        local pet = place(player, player)
        assert(pet:getMod(xi.mod.DMG) == -6200, 'Luopan did not inherit Nepote damage reduction')
        assert(pet:getMod(xi.mod.REGEN) == 12, 'Luopan did not inherit Nepote Regen')
        assert(not pet:hasStatusEffect(xi.effect.STONESKIN))
    end)

    it('uses Filiae to extend natural and Entrusted Indicolures', function()
        local player = geomancer(21461)
        local target = geomancer(21460)
        player.actions:inviteToParty(target)
        target.actions:acceptPartyInvite()
        local pos = player:getPos()
        target:setPos(pos.x + 1, pos.y, pos.z)
        player:addSpell(xi.magic.spell.INDI_REFRESH)
        player:setMP(player:getMaxMP())
        player.actions:useSpell(player, xi.magic.spell.INDI_REFRESH)
        xi.test.world:skipTime(20)
        assert(player:hasStatusEffect(xi.effect.COLURE_ACTIVE), 'Indicolure did not apply')
        local effect = player:getStatusEffect(xi.effect.COLURE_ACTIVE)
        assert(effect:getDuration() == 225000)
        xi.test.world:skipTime(4)
        player.actions:useAbility(player, xi.jobAbility.ENTRUST)
        xi.test.world:skipTime(3)
        assert(player:hasStatusEffect(xi.effect.ENTRUST), 'Entrust ability did not activate')
        player:lookAt(target:getPos())
        player:addSpell(xi.magic.spell.INDI_REGEN)
        player:setMP(player:getMaxMP())
        player.actions:useSpell(target, xi.magic.spell.INDI_REGEN)
        xi.test.world:skipTime(10)
        effect = assert(target:getStatusEffect(xi.effect.COLURE_ACTIVE), 'Entrust did not apply')
        assert(effect:getDuration() == 225000)
    end)

    if FIXTURE_ERA < 4 then
        it('keeps Dunna gated until Adoulin Finale', function()
            local player = geomancer(21463)
            player:addItem(21372)
            player:equipItem(21372, nil, xi.slot.RANGED)
            assert(player:getEquipID(xi.slot.RANGED) ~= 21372)
        end)
    else
        it('applies the ward on placement, preserves HP decay, and ends the ward on unequip', function()
            local player = geomancer(21372)
            local pet = place(player, player)
            local effect = assert(pet:getStatusEffect(xi.effect.STONESKIN), 'missing Dunna ward')
            assert(effect:getPower() == math.floor(pet:getMaxHP() * 0.30))
            assert(effect:getDuration() == 30000)
            assert(pet:getMod(xi.mod.DMG) == -6000)
            local expiry = player:getCharVar('AltonisDunnaWard445')
            assert(expiry == GetSystemTime() + 90)
            local hp = pet:getHP()
            xi.test.world:skipTime(6)
            assert(pet:getHP() < hp and effect:getPower() == math.floor(pet:getMaxHP() * 0.30))
            local remaining = effect:getPower()
            assert(utils.handleStoneskin(pet, 20, xi.attackType.PHYSICAL) == 0)
            assert(effect:getPower() == remaining - 20)
            player:addItem(21463)
            player:equipItem(21463, nil, xi.slot.RANGED)
            assert(not pet:hasStatusEffect(xi.effect.STONESKIN), 'ward survived the gear swap')
            player:equipItem(21372, nil, xi.slot.RANGED)
            assert(not pet:hasStatusEffect(xi.effect.STONESKIN))
            assert(player:getCharVar('AltonisDunnaWard445') == expiry, 'swap reset the cooldown')
            player:despawnPet()
            xi.test.world:tick(xi.tick.TIME)
            assert(not place(player, player):hasStatusEffect(xi.effect.STONESKIN), 'replacement bypassed cooldown')
        end)

        it('uses Idris +10 only when Squad carries both Idris and Dunna', function()
            local player = geomancer(21372)
            local config = { name = 'Bellkeeper', race = xi.race.HUME_M, face = 0, nation = 0,
                mjob = xi.job.GEO, sjob = 0, template = 0, mlevel = 75, slevel = 0,
                equip = { [xi.slot.MAIN] = 21070, [xi.slot.RANGED] = 21372 } }
            config.id = assert(SaveSquadMate(player:getID(), 1, config))
            local mate = assert(SpawnSquadMate(player, config))
            assert(mate:getEquipID(xi.slot.MAIN) == 21070 and mate:getEquipID(xi.slot.RANGED) == 21372)
            assert(require('modules/world41/handbells').squadPotency(mate) == 10)
            local pet = place(mate, player)
            assert(pet:getMod(xi.mod.DMG) == -6000, 'Squad Dunna reduction missing or duplicated')
            assert(pet:hasStatusEffect(xi.effect.STONESKIN), 'Squad ward missing')
        end)
    end
end)
