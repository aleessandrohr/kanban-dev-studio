#!/usr/bin/perl
# Aplica reescritas (chave<TAB>valor) num arquivo de área: troca o valor das chaves que existem e acrescenta as novas no fim.
# uso: perl apply-texts.pl <arquivo-da-area> <reescritas> [chave-para-remover ...]
use strict; use warnings;
my ($file, $edits, @remove) = @ARGV;
my %new; my @order;
open my $e, '<:raw', $edits or die "$edits: $!";
while (<$e>) { s/\r?\n$//; next if /^#/ || !/\t/; my ($k, $v) = split /\t/, $_, 2; $new{$k} = $v; push @order, $k; }
close $e;
my %rm = map { $_ => 1 } @remove;
open my $h, '<:raw', $file or die; my @lines = <$h>; close $h;
my %done; my $out = '';
for my $l (@lines) {
    if ($l =~ /^([^#\t][^\t]*)\t/) {
        my $k = $1;
        next if $rm{$k};
        if (exists $new{$k}) { $out .= "$k\t$new{$k}\n"; $done{$k} = 1; next }
    }
    $out .= $l;
}
my @added = grep { !$done{$_} } @order;
if (@added) { $out =~ s/\n*$/\n/; $out .= "\n# ---- reescrita (ADR-0081) ----\n"; $out .= "$_\t$new{$_}\n" for @added; }
open my $w, '>:raw', $file or die; print $w $out; close $w;
printf "%s: %d trocadas, %d novas, %d removidas\n", $file, scalar(keys %done), scalar(@added), scalar(@remove);
