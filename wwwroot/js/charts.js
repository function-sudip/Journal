window.renderMoodPieChart = (labels, values) => {
    const ctx = document.getElementById('moodChart');

    if (!ctx) return;

    new Chart(ctx, {
        type: 'pie',
        data: {
            labels: labels,
            datasets: [{
                data: values
            }]
        }
    });
};
