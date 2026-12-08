local handbells = require('modules/world41/handbells')
local itemObject = {}

function itemObject.onItemUnequip(player)
    handbells.onUnequip(player)
end

return itemObject
