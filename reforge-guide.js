'use strict'

function updateReforgeGuide() {
  const job = document.getElementById('job').value
  const list = document.getElementById('reforge-list')
  const link = document.getElementById('reforge-all')
  const folder = true ? 'world/' : 'world/'
  link.href = folder + '6.html' + (job ? '?job=' + encodeURIComponent(job) : '')
  list.replaceChildren()
  const orders = window.altonisReforgeOrders[job]
  if (!orders) {
    list.textContent = 'Choose a main job to see its item IDs, predecessors, costs and requirements.'
    return
  }

  for (const row of orders) {
    const details = document.createElement('details')
    const label = document.createElement('summary')
    const trade = document.createElement('p')
    const era = row.rank === 2 ? 'Adoulin Finale' : 'Reisenjima'
    const race = row.race === 'All races' ? '' : ' · ' + row.race
    label.textContent = row.name + ' · #' + row.id + ' · ' + row.slot + ' · ' + era + race
    trade.textContent = row.trade
    details.append(label, trade)
    list.append(details)
  }
}

const reforgeGuide = document.getElementById('armor-exchanges')
reforgeGuide.addEventListener('toggle', () => { if (reforgeGuide.open) updateReforgeGuide() })
document.getElementById('job').addEventListener('change', () => { if (reforgeGuide.open) updateReforgeGuide() })
document.getElementById('reset').addEventListener('click', () => { if (reforgeGuide.open) updateReforgeGuide() })
